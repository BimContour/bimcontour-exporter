using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Autodesk.Revit.DB;
using BimContour.Revit.BiExport.Core;
using Nice3point.Revit.Extensions;

namespace BimContour.Revit.BiExport.Services;

/// <summary>Rows and non-fatal diagnostics of one model extraction.</summary>
public sealed class BiExtractionResult
{
    public List<Dictionary<string, object?>> Rows { get; } = new();

    public List<BiGeometryItem> Geometry { get; } = new();

    public List<string> Warnings { get; } = new();

    public int ElementsRead { get; set; }

    public int SkippedElements { get; set; }
}

/// <summary>
///     Reads model elements visible on the active view into BI rows. Every visible model category
///     element becomes one row with the base columns of the BI element table, its instance and
///     type parameters in Tangl-compatible <c>Pars.*</c> paths, bounding coordinates and material
///     volumes. Elements hidden by the view (Hide in View, view filters, hidden categories,
///     temporary hide/isolate, worksets) are not exported. All reads are best-effort per
///     element/parameter so one problematic element does not abort the whole export.
/// </summary>
public sealed class BiModelReader
{
    private static readonly BuiltInParameter[] WidthFallbacks =
    {
        BuiltInParameter.DOOR_WIDTH,
        BuiltInParameter.WINDOW_WIDTH,
        BuiltInParameter.FAMILY_WIDTH_PARAM,
        BuiltInParameter.GENERIC_WIDTH
    };

    private static readonly BuiltInParameter[] ThicknessFallbacks =
    {
        BuiltInParameter.FAMILY_THICKNESS_PARAM,
        BuiltInParameter.GENERIC_THICKNESS
    };

    /// <summary>Builds the upload manifest from the active document (no secrets, no geometry).</summary>
    public BiExportStartRequest BuildManifest(Document document, View? activeView = null)
    {
        if (document is null) throw new ArgumentNullException(nameof(document));
        var path = SafePath(document);
        var fileName = path.Length == 0 ? string.Empty : Path.GetFileName(path);
        var revitVersion = string.Empty;
        try
        {
            revitVersion = document.Application?.VersionNumber ?? string.Empty;
        }
        catch (Exception)
        {
            // Version is informational only.
        }

        return new BiExportStartRequest
        {
            Model = new BiModelManifest
            {
                Name = ModelName(document),
                ExternalId = ExternalModelId(document),
                FileName = fileName
            },
            Document = new BiDocumentManifest
            {
                Title = SafeDocumentTitle(document),
                Path = path,
                RevitVersion = revitVersion,
                ActiveView = activeView?.Name ?? string.Empty
            },
            Client = new BiClientManifest
            {
                Version = typeof(BiModelReader).Assembly.GetName().Version?.ToString() ?? "1.0.0"
            }
        };
    }

    /// <summary>
    ///     Export scope is the active view. Schedules, sheets and other non-graphical views have no
    ///     visible model geometry, so they are rejected with a clear message before an upload starts.
    /// </summary>
    public static void ValidateActiveView(View? activeView)
    {
        if (activeView is null)
            throw new InvalidOperationException("В документе нет активного вида. Откройте план, 3D-вид или разрез и повторите выгрузку.");
        if (activeView.IsTemplate)
            throw new InvalidOperationException("Активный вид «" + activeView.Name + "» является шаблоном вида. Откройте обычный графический вид.");
        if (activeView is not View3D && activeView is not ViewPlan && activeView is not ViewSection && activeView is not ViewDrafting)
            throw new InvalidOperationException("Активный вид «" + activeView.Name + "» (" + activeView.ViewType + ") не является графическим. Откройте план, 3D-вид, разрез или фасад: выгружаются только видимые на нём элементы.");
    }

    /// <summary>Human-readable name and type of the active view for the export log and UI.</summary>
    public static string DescribeActiveView(View? activeView)
    {
        if (activeView is null) return "нет активного вида";
        return "«" + activeView.Name + "» (" + activeView.ViewType + ")";
    }

    /// <summary>Display name of the model: document title, then file name, then a neutral fallback.</summary>
    public static string ModelName(Document document)
    {
        var title = SafeDocumentTitle(document);
        if (title.Length > 0) return title;
        var path = SafePath(document);
        if (path.Length > 0)
        {
            var fileName = Path.GetFileNameWithoutExtension(path);
            if (!string.IsNullOrWhiteSpace(fileName)) return fileName;
        }

        return "Модель Revit";
    }

    /// <summary>
    ///     Stable identity used by the server to attach repeated exports to the same model.
    ///     ProjectGuid is preferred; unsaved documents without it fall back to the title.
    /// </summary>
    public static string ExternalModelId(Document document)
    {
        try
        {
            // ProjectInfo.ProjectGuid существует не во всех версиях Revit API (например, R22),
            // поэтому читаем свойство reflectively, когда оно доступно.
            var info = document.ProjectInformation;
            var property = info?.GetType().GetProperty("ProjectGuid");
            if (property is not null && property.GetValue(info) is Guid projectGuid && projectGuid != Guid.Empty)
                return "revit-project:" + projectGuid.ToString("D");
        }
        catch (Exception)
        {
            // Fall back to the path/title below.
        }

        var path = SafePath(document);
        if (path.Length > 0) return "revit-path:" + path.ToLowerInvariant();
        return "revit-title:" + SafeDocumentTitle(document).ToLowerInvariant();
    }

    /// <summary>
    ///     Extracts model elements visible in <paramref name="activeView" /> into rows. Must run on
    ///     the Revit main thread (for example via <c>RevitTaskExecutor.Post</c>). Uploading happens
    ///     later on the UI thread.
    /// </summary>
    public BiExtractionResult ReadRows(
        Document document,
        View activeView,
        string versionId,
        string modelName,
        bool exportGeometry,
        Action<int, int>? progress,
        System.Threading.CancellationToken cancellationToken)
    {
        if (document is null) throw new ArgumentNullException(nameof(document));
        ValidateActiveView(activeView);
        var result = new BiExtractionResult();
        // FilteredElementCollector(document, view.Id) returns elements whose graphics may be
        // visible in this view: it respects category visibility, Hide in View, view filters,
        // worksets and similar view-specific settings. The extra per-element checks cover
        // temporary hide/isolate and any element IsHidden reports for the active view.
        var elements = new FilteredElementCollector(document, activeView.Id)
            .WhereElementIsNotElementType()
            .ToElements()
            .Where(IsModelElement)
            .Where(element => IsElementVisibleInView(element, activeView))
            .OrderBy(element => SafeId(element))
            .ToList();
        var total = elements.Count;
        var typeCache = new Dictionary<long, ElementType?>();
        var elNum = 0;

        foreach (var element in elements)
        {
            cancellationToken.ThrowIfCancellationRequested();
            elNum++;
            try
            {
                var row = ReadElement(document, element, elNum, versionId, modelName, typeCache);
                result.Rows.Add(row);
                result.ElementsRead++;
                if (exportGeometry)
                {
                    try
                    {
                        var geometry = ReadGeometry(element, element.UniqueId);
                        if (geometry is not null) result.Geometry.Add(geometry);
                    }
                    catch (Exception exception)
                    {
                        if (result.Warnings.Count < 10)
                            result.Warnings.Add("Геометрия элемента " + SafeId(element).ToString(CultureInfo.InvariantCulture) + ": " + exception.Message);
                    }
                }
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception exception)
            {
                result.SkippedElements++;
                if (result.Warnings.Count < 10)
                {
                    result.Warnings.Add(
                        "Элемент " + SafeId(element).ToString(CultureInfo.InvariantCulture) + ": " + exception.Message);
                }
            }

            if (elNum % 25 == 0 || elNum == total) progress?.Invoke(elNum, total);
        }

        return result;
    }

    private static Dictionary<string, object?> ReadElement(
        Document document,
        Element element,
        int elNum,
        string versionId,
        string modelName,
        IDictionary<long, ElementType?> typeCache)
    {
        var elementId = SafeId(element);
        var uniqueId = element.UniqueId;
        var type = ResolveType(document, element, typeCache);
        var typeName = SafeName(type);
        var elementName = SafeName(element);
        if (elementName.Length == 0) elementName = typeName;
        var categoryName = SafeCategoryName(element);

        var row = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["Id"] = elementId.ToString(CultureInfo.InvariantCulture),
            ["Guid"] = uniqueId,
            ["ElementGuid"] = uniqueId,
            ["ElNum"] = elNum,
            ["Name"] = elementName,
            ["Type"] = typeName,
            ["Category"] = categoryName,
            ["ModelVersionId"] = versionId,
            ["ModelName"] = modelName,
            ["IsRef"] = 0
        };

        // Instance parameters: "Pars.<Имя>".
        foreach (var parameter in SafeParameters(element))
        {
            var name = SafeParameterName(parameter);
            if (name.Length == 0) continue;
            var key = BiFieldNames.ForInstance(name);
            if (row.ContainsKey(key)) continue;
            var value = ReadParameterValue(parameter);
            if (value is not null) row[key] = value;
        }

        // Type parameters: "Pars.Тип.Pars.<Имя>".
        foreach (var parameter in SafeParameters(type))
        {
            var name = SafeParameterName(parameter);
            if (name.Length == 0) continue;
            var key = BiFieldNames.ForType(name);
            if (row.ContainsKey(key)) continue;
            var value = ReadParameterValue(parameter);
            if (value is not null) row[key] = value;
        }

        AddComputedFields(row, element, type, categoryName);
        return row;
    }

    private static void AddComputedFields(
        IDictionary<string, object?> row,
        Element element,
        ElementType? type,
        string categoryName)
    {
        // Tangl-compatible built-in quantities: area in m², volume in m³, lengths in mm.
        var area = ReadBuiltIn(element, BuiltInParameter.HOST_AREA_COMPUTED, UnitTypeId.SquareMeters);
        if (area is not null) row["Pars.Площадь"] = area;
        var volume = ReadBuiltIn(element, BuiltInParameter.HOST_VOLUME_COMPUTED, UnitTypeId.CubicMeters);
        if (volume is not null) row["Pars.Объем"] = volume;
        var length = ReadBuiltIn(element, BuiltInParameter.CURVE_ELEM_LENGTH, UnitTypeId.Millimeters);
        if (length is not null) row["Pars.Длина"] = length;

        // BI formulas address Width as an instance field of doors/windows. In Revit it is often a
        // type parameter or a category built-in, so the instance key is filled as an alias.
        if (!row.ContainsKey("Pars.Ширина"))
        {
            var width = ReadParameterValue(type?.LookupParameter("Ширина"))
                ?? ReadParameterValue(element.LookupParameter("Ширина"));
            if (width is null)
            {
                foreach (var builtIn in WidthFallbacks)
                {
                    width = ReadBuiltIn(element, builtIn, UnitTypeId.Millimeters)
                        ?? ReadBuiltIn(type, builtIn, UnitTypeId.Millimeters);
                    if (width is not null) break;
                }
            }

            if (width is not null) row["Pars.Ширина"] = width;
        }

        // "Pars.Тип.Pars.Толщина" is a core BI field; some families expose it only as a built-in.
        if (!row.ContainsKey("Pars.Тип.Pars.Толщина"))
        {
            var thickness = ReadParameterValue(type?.LookupParameter("Толщина"));
            if (thickness is null)
            {
                foreach (var builtIn in ThicknessFallbacks)
                {
                    thickness = ReadBuiltIn(type, builtIn, UnitTypeId.Millimeters);
                    if (thickness is not null) break;
                }
            }

            if (thickness is not null) row["Pars.Тип.Pars.Толщина"] = thickness;
        }

        // Bounding box extreme Z coordinates in model coordinates, mm (Tangl convention).
        try
        {
            var box = element.get_BoundingBox(null);
            if (box is not null)
            {
                row["Boundings.Top"] = BiFieldNames.FormatNumber(
                    UnitUtils.ConvertFromInternalUnits(box.Max.Z, UnitTypeId.Millimeters));
                row["Boundings.Bottom"] = BiFieldNames.FormatNumber(
                    UnitUtils.ConvertFromInternalUnits(box.Min.Z, UnitTypeId.Millimeters));
            }
        }
        catch (Exception)
        {
            // Some elements (rooms, annotations without geometry) have no bounding box.
        }

        // Material volumes in m³, largest first: Materials.0.Volume, Materials.1.Volume, …
        try
        {
            var materialIds = element.GetMaterialIds(false);
            var volumes = new List<double>();
            if (materialIds is not null)
            {
                foreach (var materialId in materialIds)
                {
                    try
                    {
                        var raw = element.GetMaterialVolume(materialId);
                        if (double.IsNaN(raw) || double.IsInfinity(raw) || raw <= 0) continue;
                        var cubicMeters = UnitUtils.ConvertFromInternalUnits(raw, UnitTypeId.CubicMeters);
                        if (cubicMeters > 0) volumes.Add(cubicMeters);
                    }
                    catch (Exception)
                    {
                        // A single unreadable material does not hide the others.
                    }
                }
            }

            volumes.Sort((left, right) => right.CompareTo(left));
            for (var index = 0; index < volumes.Count; index++)
                row["Materials." + index.ToString(CultureInfo.InvariantCulture) + ".Volume"] =
                    BiFieldNames.FormatNumber(volumes[index]);
        }
        catch (Exception)
        {
            // Elements without material quantities simply carry no Materials.* fields.
        }
    }

    private static string? ReadBuiltIn(Element? element, BuiltInParameter builtIn, ForgeTypeId targetUnit)
    {
        if (element is null) return null;
        try
        {
            var parameter = element.get_Parameter(builtIn);
            if (parameter is null || parameter.StorageType != StorageType.Double) return null;
            var raw = parameter.AsDouble();
            if (double.IsNaN(raw) || double.IsInfinity(raw)) return null;
            return BiFieldNames.FormatNumber(UnitUtils.ConvertFromInternalUnits(raw, targetUnit));
        }
        catch (Exception)
        {
            return null;
        }
    }

    // One element's mesh is capped to keep a pathological family from consuming gigabytes:
    // 150000 triangles * 9 doubles ≈ 10.8 MB of JSON. Larger elements fall back to their bounds box.
    private const int MaxGeometryDoubles = 150_000 * 9;
    private const double FeetToMeters = 0.3048d;

    /// <summary>
    ///     Builds viewer geometry: a triangulated mesh of the element (metres, Revit X/Y/Z) or,
    ///     when there is no solid geometry or it exceeds the cap, its axis-aligned bounds box.
    /// </summary>
    private static BiGeometryItem? ReadGeometry(Element element, string guid)
    {
        var fallback = ReadGeometryBounds(element, guid);
        var positions = new List<double>(1024);
        try
        {
            var options = new Options
            {
                ComputeReferences = false,
                IncludeNonVisibleObjects = false,
                DetailLevel = ViewDetailLevel.Fine
            };
            if (!CollectGeometry(element.get_Geometry(options), positions, 0)) positions.Clear();
        }
        catch (Exception)
        {
            positions.Clear();
        }

        if (positions.Count >= 9 && positions.Count % 9 == 0)
            return new BiGeometryItem { Guid = guid, Positions = positions.ToArray() };
        return fallback;
    }

    private static BiGeometryItem? ReadGeometryBounds(Element element, string guid)
    {
        try
        {
            var box = element.get_BoundingBox(null);
            if (box is null) return null;
            var min = new[] { box.Min.X * FeetToMeters, box.Min.Y * FeetToMeters, box.Min.Z * FeetToMeters };
            var max = new[] { box.Max.X * FeetToMeters, box.Max.Y * FeetToMeters, box.Max.Z * FeetToMeters };
            if (!min.Concat(max).All(value => !double.IsNaN(value) && !double.IsInfinity(value))) return null;
            return new BiGeometryItem
            {
                Guid = guid,
                Bounds = new BiGeometryBounds
                {
                    Min = new[] { Math.Min(min[0], max[0]), Math.Min(min[1], max[1]), Math.Min(min[2], max[2]) },
                    Max = new[] { Math.Max(min[0], max[0]), Math.Max(min[1], max[1]), Math.Max(min[2], max[2]) }
                }
            };
        }
        catch (Exception)
        {
            return null;
        }
    }

    private static bool CollectGeometry(GeometryElement? geometry, List<double> positions, int depth)
    {
        if (geometry is null || depth > 4) return true;
        foreach (var item in geometry)
        {
            switch (item)
            {
                case Mesh mesh:
                    if (!AppendMesh(mesh, positions)) return false;
                    break;
                case Solid solid:
                    foreach (Face face in solid.Faces)
                    {
                        try
                        {
                            var mesh = face.Triangulate(0.5);
                            if (mesh is not null && !AppendMesh(mesh, positions)) return false;
                        }
                        catch (Exception)
                        {
                            // One face that cannot be triangulated does not block the other faces.
                        }
                    }
                    break;
                case GeometryInstance instance:
                    if (!CollectGeometry(instance.GetInstanceGeometry(), positions, depth + 1)) return false;
                    break;
            }
        }

        return true;
    }

    private static bool AppendMesh(Mesh mesh, List<double> positions)
    {
        var count = mesh.NumTriangles;
        if (positions.Count + count * 9L > MaxGeometryDoubles) return false;
        for (var triangleIndex = 0; triangleIndex < count; triangleIndex++)
        {
            var triangle = mesh.get_Triangle(triangleIndex);
            for (var vertexIndex = 0; vertexIndex < 3; vertexIndex++)
            {
                var vertex = triangle.get_Vertex(vertexIndex);
                positions.Add(vertex.X * FeetToMeters);
                positions.Add(vertex.Y * FeetToMeters);
                positions.Add(vertex.Z * FeetToMeters);
            }
        }

        return true;
    }

    /// <summary>
    ///     Converts a numeric parameter to the canonical BI units where its data type is known:
    ///     lengths → mm, areas → m², volumes → m³, angles → degrees, mass → kg, linear mass → kg/m.
    ///     Unitless numbers and uncommon quantities keep the raw Revit value.
    /// </summary>
    private static string? ReadParameterValue(Parameter? parameter)
    {
        if (parameter is null) return null;
        try
        {
            switch (parameter.StorageType)
            {
                case StorageType.String:
                    {
                        var text = parameter.AsString();
                        return string.IsNullOrEmpty(text) ? null : text;
                    }
                case StorageType.Integer:
                    return parameter.AsInteger().ToString(CultureInfo.InvariantCulture);
                case StorageType.Double:
                    {
                        var raw = parameter.AsDouble();
                        if (double.IsNaN(raw) || double.IsInfinity(raw)) return null;
                        return BiFieldNames.FormatNumber(ConvertToCanonicalUnit(parameter, raw));
                    }
                default:
                    // ElementId-typed parameters (materials, levels, phases) are not BI values.
                    return null;
            }
        }
        catch (Exception)
        {
            return null;
        }
    }

    private static double ConvertToCanonicalUnit(Parameter parameter, double raw)
    {
        try
        {
            var dataType = parameter.Definition.GetDataType();
            if (dataType is null) return raw;
            if (SpecTypeId.Length.Equals(dataType))
                return UnitUtils.ConvertFromInternalUnits(raw, UnitTypeId.Millimeters);
            if (SpecTypeId.Area.Equals(dataType))
                return UnitUtils.ConvertFromInternalUnits(raw, UnitTypeId.SquareMeters);
            if (SpecTypeId.Volume.Equals(dataType))
                return UnitUtils.ConvertFromInternalUnits(raw, UnitTypeId.CubicMeters);
            if (SpecTypeId.Angle.Equals(dataType))
                return UnitUtils.ConvertFromInternalUnits(raw, UnitTypeId.Degrees);
            if (SpecTypeId.Mass.Equals(dataType))
                return UnitUtils.ConvertFromInternalUnits(raw, UnitTypeId.Kilograms);
            if (SpecTypeId.MassPerUnitLength.Equals(dataType))
                return UnitUtils.ConvertFromInternalUnits(raw, UnitTypeId.KilogramsPerMeter);
        }
        catch (Exception)
        {
            // Unsupported/quantity-less definitions keep the raw value.
        }

        return raw;
    }

    private static bool IsModelElement(Element element)
    {
        try
        {
            if (element is ElementType) return false;
            var category = element.Category;
            if (category is null || category.CategoryType != CategoryType.Model) return false;
            var categoryId = category.Id.ToLong();
            return categoryId != (long)BuiltInCategory.OST_ProjectInformation;
        }
        catch (Exception)
        {
            return false;
        }
    }

    private static bool IsElementVisibleInView(Element element, View view)
    {
        try
        {
            if (element.IsHidden(view)) return false;
            if (view.IsTemporaryHideIsolateActive()
                && !view.IsElementVisibleInTemporaryViewMode(TemporaryViewMode.TemporaryHideIsolate, element.Id))
            {
                return false;
            }

            return true;
        }
        catch (Exception)
        {
            // An element whose visibility cannot be determined is not safely exportable.
            return false;
        }
    }

    private static ElementType? ResolveType(
        Document document,
        Element element,
        IDictionary<long, ElementType?> cache)
    {
        try
        {
            var typeId = element.GetTypeId();
            if (typeId is null || typeId == ElementId.InvalidElementId) return null;
            var key = typeId.ToLong();
            if (cache.TryGetValue(key, out var cached)) return cached;

            ElementType? type = null;
            try
            {
                type = document.GetElement(typeId) as ElementType;
            }
            catch (Exception)
            {
                // A stale or negative type id cannot be resolved; the element simply has no type.
            }

            cache[key] = type;
            return type;
        }
        catch (Exception)
        {
            return null;
        }
    }

    private static IList<Parameter> SafeParameters(Element? element)
    {
        if (element is null) return Array.Empty<Parameter>();
        try
        {
            return element.GetOrderedParameters() ?? Array.Empty<Parameter>();
        }
        catch (Exception)
        {
            return Array.Empty<Parameter>();
        }
    }

    private static string SafeParameterName(Parameter parameter)
    {
        try
        {
            return parameter.Definition?.Name?.Trim() ?? string.Empty;
        }
        catch (Exception)
        {
            return string.Empty;
        }
    }

    private static long SafeId(Element element)
    {
        try
        {
            return element.Id.ToLong();
        }
        catch (Exception)
        {
            return 0;
        }
    }

    private static string SafeName(Element? element)
    {
        try
        {
            return element?.Name ?? string.Empty;
        }
        catch (Exception)
        {
            return string.Empty;
        }
    }

    private static string SafeCategoryName(Element element)
    {
        try
        {
            return element.Category?.Name ?? string.Empty;
        }
        catch (Exception)
        {
            return string.Empty;
        }
    }

    private static string SafeDocumentTitle(Document document)
    {
        try
        {
            return document.Title ?? string.Empty;
        }
        catch (Exception)
        {
            return string.Empty;
        }
    }

    private static string SafePath(Document document)
    {
        try
        {
            return document.PathName ?? string.Empty;
        }
        catch (Exception)
        {
            return string.Empty;
        }
    }
}
