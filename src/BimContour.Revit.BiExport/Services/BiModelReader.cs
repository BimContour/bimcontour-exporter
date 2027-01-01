using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Architecture;
using Autodesk.Revit.DB.Mechanical;
using BimContour.Revit.BiExport.Core;
using Nice3point.Revit.Extensions;

namespace BimContour.Revit.BiExport.Services;

/// <summary>Rows and non-fatal diagnostics of one model extraction.</summary>
public sealed class BiExtractionResult
{
    public List<Dictionary<string, object?>> Rows { get; } = new();

    public List<BiGeometryItem> Geometry { get; } = new();

    public Dictionary<string, int> GeometrySkips { get; } = new();

    public void SkipGeometry(string reason)
    {
        GeometrySkips.TryGetValue(reason, out var count);
        GeometrySkips[reason] = count + 1;
    }

    public List<string> Warnings { get; } = new();

    public int ElementsRead { get; set; }

    public int SkippedElements { get; set; }
}

/// <summary>
///     State of one active-view extraction. The element list and accumulated rows are built on the
///     Revit main thread and are read in small batches through <see cref="BiModelReader.ReadNextBatch" />,
///     so the modeless progress window stays responsive and can show processed/total element counts.
/// </summary>
public sealed class BiExtractionPlan
{
    internal BiExtractionPlan(Document document, View activeView, List<Element> elements)
    {
        Document = document;
        ActiveView = activeView;
        Elements = elements;
    }

    internal Document Document { get; }

    internal View ActiveView { get; }

    internal List<Element> Elements { get; }

    internal Dictionary<long, ElementType?> TypeCache { get; } = new();

    public int Total => Elements.Count;

    public int Processed { get; internal set; }

    public bool IsComplete => Processed >= Total;

    public BiExtractionResult Result { get; } = new();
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
    private const int ExtractionBatchSize = 100;
    private const int MaxObjectParameterDepth = 4;
    private const double TubeRadiusMeters = 0.02d;
    private const int TubeSides = 6;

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
    public BiExtractionPlan PlanExtraction(Document document, View activeView)
    {
        if (document is null) throw new ArgumentNullException(nameof(document));
        ValidateActiveView(activeView);

        // FilteredElementCollector(document, view.Id) returns elements whose graphics may be
        // visible in this view: it respects category visibility, Hide in View, view filters,
        // worksets and similar view-specific settings. The extra per-element checks cover
        // temporary hide/isolate and any element IsHidden reports for the active view.
        var elements = new FilteredElementCollector(document, activeView.Id)
            .WhereElementIsNotElementType()
            .ToElements()
            .Where(element => element is Grid || IsModelElement(element))
            .Where(element => IsElementVisibleInView(element, activeView))
            .OrderBy(element => SafeId(element))
            .ToList();

        // Revit 2022+ railing systems are compound elements: TopRail, HandRail, balusters/posts and
        // panels are dependent elements. The view collector does not reliably return all of them,
        // while Railing.GetDependentElements does. Add the railing-owned pieces explicitly; the
        // view's own visibility rules still decide whether the parent railing is exported at all.
        var knownIds = new HashSet<long>(elements.Select(SafeId));
        if (activeView is View3D view3D)
        {
            // Some 3D views do not return datum grids in their view-scoped collector.
            if (!activeView.GetCategoryHidden(new ElementId(BuiltInCategory.OST_Grids)))
            {
                foreach (var grid in new FilteredElementCollector(document).OfClass(typeof(Grid)).OfType<Grid>())
                {
                    if (IsElementVisibleInView(grid, activeView) && knownIds.Add(SafeId(grid))) elements.Add(grid);
                }
            }
            // Rooms usually have no visible 3D graphics. Include placed rooms on the
            // exported levels in the view's phase, including in geometry-only views.
            var levels = new HashSet<ElementId>(elements.Select(element => FindPlanLevel(document, element)?.Id)
                .OfType<ElementId>());
            var phaseId = activeView.get_Parameter(BuiltInParameter.VIEW_PHASE)?.AsElementId();
            var section = view3D.IsSectionBoxActive ? view3D.GetSectionBox() : null;
            foreach (var room in new FilteredElementCollector(document).OfCategory(BuiltInCategory.OST_Rooms)
                .WhereElementIsNotElementType().OfType<Room>())
            {
                if (!levels.Contains(room.LevelId) || room.Area <= 0 ||
                    (phaseId is not null && room.get_Parameter(BuiltInParameter.ROOM_PHASE)?.AsElementId() is ElementId roomPhase
                        && !roomPhase.Equals(phaseId)) ||
                    (section is not null && !RoomIntersectsSection(room, section)))
                    continue;
                if (knownIds.Add(SafeId(room))) elements.Add(room);
            }
        }
        foreach (var railing in elements.OfType<Railing>().ToList())
        {
            try
            {
                foreach (var dependentId in railing.GetDependentElements(null))
                {
                    try
                    {
                        var dependent = document.GetElement(dependentId);
                        if (dependent is null || dependent is ElementType || !IsRailingRelatedElement(dependent))
                            continue;
                        if (knownIds.Add(SafeId(dependent))) elements.Add(dependent);
                    }
                    catch (Exception)
                    {
                        // One unreadable railing component does not hide the remaining parts.
                    }
                }
            }
            catch (Exception)
            {
                // The parent railing and its directly available geometry are still exported.
            }
        }

        elements = elements.OrderBy(element => SafeId(element)).ToList();
        return new BiExtractionPlan(document, activeView, elements);
    }

    /// <summary>
    ///     Processes the next slice of a prepared extraction on the Revit main thread. Returns the
    ///     new processed count; <see cref="BiExtractionPlan.IsComplete" /> becomes true after the last
    ///     element. Callers await one batch at a time so WPF can repaint between Revit callbacks.
    /// </summary>
    public int ReadNextBatch(
        BiExtractionPlan plan,
        string versionId,
        string modelName,
        bool exportGeometry,
        int maxElements,
        System.Threading.CancellationToken cancellationToken)
    {
        if (plan is null) throw new ArgumentNullException(nameof(plan));
        if (maxElements < 1) throw new ArgumentOutOfRangeException(nameof(maxElements));

        var end = Math.Min(plan.Processed + maxElements, plan.Total);
        while (plan.Processed < end)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var element = plan.Elements[plan.Processed];
            var elNum = plan.Processed + 1;
            try
            {
                var row = ReadElement(plan.Document, plan.ActiveView, element, elNum, versionId, modelName, plan.TypeCache);
                plan.Result.Rows.Add(row);
                plan.Result.ElementsRead++;
                if (exportGeometry && (element is Room || element is Grid))
                {
                    plan.Result.SkipGeometry("planOnly");
                }
                else if (exportGeometry)
                {
                    try
                    {
                        var geometry = ReadGeometry(element, plan.ActiveView, element.UniqueId, out var reason);
                        if (geometry is not null) plan.Result.Geometry.Add(geometry);
                        else plan.Result.SkipGeometry(reason);
                    }
                    catch (Exception exception)
                    {
                        plan.Result.SkipGeometry("readError");
                        if (plan.Result.Warnings.Count < 10)
                            plan.Result.Warnings.Add("Геометрия элемента " + SafeId(element).ToString(CultureInfo.InvariantCulture) + ": " + exception.Message);
                    }
                }
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception exception)
            {
                plan.Result.SkippedElements++;
                if (plan.Result.Warnings.Count < 10)
                {
                    plan.Result.Warnings.Add(
                        "Элемент " + SafeId(element).ToString(CultureInfo.InvariantCulture) + ": " + exception.Message);
                }
            }

            plan.Processed++;
        }

        return plan.Processed;
    }

    /// <summary>
    ///     Synchronous extraction entry point kept for callers outside the modeless window.
    ///     The UI uses <see cref="PlanExtraction" /> + <see cref="ReadNextBatch" /> to update progress
    ///     between Revit callbacks.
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
        var plan = PlanExtraction(document, activeView);
        while (!plan.IsComplete)
        {
            ReadNextBatch(plan, versionId, modelName, exportGeometry, ExtractionBatchSize, cancellationToken);
            progress?.Invoke(plan.Processed, plan.Total);
        }

        if (plan.Total == 0) progress?.Invoke(0, 0);
        return plan.Result;
    }

    private static Dictionary<string, object?> ReadElement(
        Document document,
        View activeView,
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

        if (element is Grid grid)
        {
            row["IsRef"] = 1;
            row["Plan.Kind"] = "grid";
            IList<Curve>? viewCurves = null;
            if (activeView is ViewPlan planView)
            {
                try
                {
                    viewCurves = grid.GetCurvesInView(DatumExtentType.ViewSpecific, planView);
                }
                catch (Autodesk.Revit.Exceptions.ArgumentException)
                {
                    // This datum has no extents in the view. Keep the model curve.
                }
                if (viewCurves is { Count: > 0 } && planView.GenLevel is Level viewLevel)
                    row["Plan.Level"] = viewLevel.Name;
            }
            var curves = viewCurves is { Count: > 0 } ? viewCurves : new[] { grid.Curve };
            row["Plan.GridCurves"] = string.Join("|", curves.Select(curve => EncodePlanPoints(curve.Tessellate())));
            return row;
        }

        // Instance parameters: "Pars.<Имя>"; type parameters: "Pars.Тип.Pars.<Имя>".
        // ElementId-valued parameters are references to model objects with their own parameters.
        // They are exported as child branches of the same field tree, e.g.
        // "Pars.Тип.Pars.Профиль.Pars.KS_Периметр".
        var context = new ObjectParameterContext(document, typeCache);
        AddParameters(row, element, BiFieldNames.InstancePrefix, context, 0);
        AddParameters(row, type, BiFieldNames.TypePrefix, context, 0);

        AddComputedFields(row, element, type, categoryName);
        AddPlanFields(row, document, element, type);
        return row;
    }

    private static Level? FindPlanLevel(Document document, Element element)
    {
        if (element.LevelId != ElementId.InvalidElementId && document.GetElement(element.LevelId) is Level level)
            return level;
        var reference = element.get_Parameter(BuiltInParameter.INSTANCE_REFERENCE_LEVEL_PARAM)?.AsElementId()
            ?? element.get_Parameter(BuiltInParameter.FAMILY_LEVEL_PARAM)?.AsElementId();
        return reference is null || reference == ElementId.InvalidElementId ? null : document.GetElement(reference) as Level;
    }

    private static bool RoomIntersectsSection(Room room, BoundingBoxXYZ section)
    {
        var bounds = room.get_BoundingBox(null);
        if (bounds is null) return false;
        var inverse = section.Transform.Inverse;
        var corners = from x in new[] { bounds.Min.X, bounds.Max.X }
                      from y in new[] { bounds.Min.Y, bounds.Max.Y }
                      from z in new[] { bounds.Min.Z, bounds.Max.Z }
                      select inverse.OfPoint(bounds.Transform.OfPoint(new XYZ(x, y, z)));
        var points = corners.ToArray();
        return points.Min(p => p.X) <= section.Max.X && points.Max(p => p.X) >= section.Min.X
            && points.Min(p => p.Y) <= section.Max.Y && points.Max(p => p.Y) >= section.Min.Y
            && points.Min(p => p.Z) <= section.Max.Z && points.Max(p => p.Z) >= section.Min.Z;
    }

    private static void AddPlanFields(Dictionary<string, object?> row, Document document, Element element, ElementType? type)
    {
        var category = element.Category?.Id.ToLong();
        var kind = category switch
        {
            (long)BuiltInCategory.OST_Rooms => "room",
            (long)BuiltInCategory.OST_Doors => "door",
            (long)BuiltInCategory.OST_Windows => "window",
            (long)BuiltInCategory.OST_Walls => "wall",
            (long)BuiltInCategory.OST_Columns or (long)BuiltInCategory.OST_StructuralColumns => "column",
            _ => null
        };
        if (kind is null) return;
        row["Plan.Kind"] = kind;
        var level = FindPlanLevel(document, element);
        if (level is not null)
        {
            row["Plan.Level"] = level.Name;
            row["Plan.Elevation"] = UnitUtils.ConvertFromInternalUnits(level.ProjectElevation, UnitTypeId.Meters);
        }
        if (kind == "door")
        {
            row["Plan.DoorWidth"] = ReadParameterValue(element.get_Parameter(BuiltInParameter.DOOR_WIDTH))
                ?? ReadParameterValue(type?.get_Parameter(BuiltInParameter.DOOR_WIDTH));
            row["Plan.DoorHeight"] = ReadParameterValue(element.get_Parameter(BuiltInParameter.DOOR_HEIGHT))
                ?? ReadParameterValue(type?.get_Parameter(BuiltInParameter.DOOR_HEIGHT));
            row["Plan.DoorLength"] = ReadParameterValue(element.LookupParameter("Длина"))
                ?? ReadParameterValue(element.LookupParameter("Length"))
                ?? ReadParameterValue(type?.LookupParameter("Длина"))
                ?? ReadParameterValue(type?.LookupParameter("Length"));
        }
        if (element is Wall wall)
        {
            var bounds = wall.get_BoundingBox(null);
            row["Plan.WallHeight"] = bounds is null
                ? (object?)ReadParameterValue(wall.get_Parameter(BuiltInParameter.WALL_USER_HEIGHT_PARAM))
                : UnitUtils.ConvertFromInternalUnits(bounds.Max.Z - bounds.Min.Z, UnitTypeId.Millimeters);
            row["Plan.WallWidth"] = UnitUtils.ConvertFromInternalUnits(wall.Width, UnitTypeId.Millimeters);
        }
        if (element is not Room room) return;
        row["Plan.RoomNumber"] = room.Number;
        row["Plan.RoomName"] = room.get_Parameter(BuiltInParameter.ROOM_NAME)?.AsString();
        row["Plan.RoomDepartment"] = room.get_Parameter(BuiltInParameter.ROOM_DEPARTMENT)?.AsString();
        row["Plan.RoomArea"] = UnitUtils.ConvertFromInternalUnits(room.Area, UnitTypeId.SquareMeters);
        using var options = new SpatialElementBoundaryOptions();
        var boundaries = room.GetBoundarySegments(options);
        if (boundaries is null) return;
        row["Plan.RoomBoundary"] = string.Join("|", boundaries.Select(loop =>
            EncodePlanPoints(loop.SelectMany(segment => segment.GetCurve().Tessellate()))));
    }

    private static string EncodePlanPoints(IEnumerable<XYZ> points) => string.Join(";", points.Select(point =>
        string.Format(CultureInfo.InvariantCulture, "{0:R},{1:R}", point.X * 0.3048, point.Y * 0.3048)));

    private sealed class ObjectParameterContext
    {
        public ObjectParameterContext(Document document, IDictionary<long, ElementType?> typeCache)
        {
            Document = document;
            TypeCache = typeCache;
        }

        public Document Document { get; }

        public IDictionary<long, ElementType?> TypeCache { get; }

        public HashSet<long> ActiveObjects { get; } = new();
    }

    /// <summary>
    ///     Writes scalar parameters of one object and, for ElementId parameters, the referenced
    ///     object's identity and child parameters. Child keys extend the parent parameter path,
    ///     producing the dotted Pars.* tree understood by BimContour BI.
    /// </summary>
    private static void AddParameters(
        IDictionary<string, object?> row,
        Element? owner,
        string prefix,
        ObjectParameterContext context,
        int objectDepth)
    {
        if (owner is null) return;
        foreach (var parameter in SafeParameters(owner))
        {
            var name = SafeParameterName(parameter);
            if (name.Length == 0) continue;
            var key = BiFieldNames.Append(prefix, name);
            var value = ReadParameterValue(parameter);
            if (value is not null)
            {
                if (!row.ContainsKey(key)) row[key] = value;
                continue;
            }

            if (parameter.StorageType == StorageType.ElementId && objectDepth < MaxObjectParameterDepth)
                AddObjectParameters(row, parameter, key, context, objectDepth);
        }
    }

    private static void AddObjectParameters(
        IDictionary<string, object?> row,
        Parameter parameter,
        string objectPath,
        ObjectParameterContext context,
        int objectDepth)
    {
        try
        {
            if (parameter.Definition is InternalDefinition definition
                && (definition.BuiltInParameter == BuiltInParameter.ELEM_FAMILY_AND_TYPE_PARAM
                    || definition.BuiltInParameter == BuiltInParameter.ELEM_FAMILY_PARAM
                    || definition.BuiltInParameter == BuiltInParameter.SYMBOL_ID_PARAM))
            {
                return;
            }

            var referencedId = parameter.AsElementId();
            if (referencedId is null || referencedId == ElementId.InvalidElementId) return;
            var referencedKey = referencedId.ToLong();
            if (referencedKey <= 0 || !context.ActiveObjects.Add(referencedKey)) return;
            try
            {
                var referenced = context.Document.GetElement(referencedId);
                if (referenced is null) return;
                AddTextLeaf(row, objectPath, "Name", SafeName(referenced));
                var referencedType = ResolveType(context.Document, referenced, context.TypeCache);
                AddTextLeaf(row, objectPath, "Type", SafeName(referencedType));
                AddTextLeaf(row, objectPath, "Category", SafeCategoryName(referenced));
                AddParameters(row, referenced, objectPath + ".Pars", context, objectDepth + 1);
            }
            finally
            {
                context.ActiveObjects.Remove(referencedKey);
            }
        }
        catch (Exception)
        {
            // An unresolved object reference does not drop the owning element or its other fields.
        }
    }

    private static void AddTextLeaf(IDictionary<string, object?> row, string objectPath, string leaf, string value)
    {
        if (string.IsNullOrWhiteSpace(value)) return;
        var key = BiFieldNames.Append(objectPath, leaf);
        if (!row.ContainsKey(key)) row[key] = value;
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

    // Limit each mesh to 150,000 triangles. Keep the BI row when exceeded.
    private const int MaxGeometryDoubles = 150_000 * 9;
    private const double FeetToMeters = 0.3048d;

    /// <summary>
    ///     Builds viewer geometry: a triangulated mesh of the element (metres, Revit X/Y/Z).
    ///     Geometry is requested for the active export view (<c>Options.View</c>): Revit returns the
    ///     view's cut/clipped geometry, active section-box clipping and view-specific detail level
    ///     instead of the full uncut model geometry. Railings and their curve-based components are
    ///     additionally converted to thin six-sided tubes, so their rails and handrails are visible
    ///     in a triangle-only viewer. Elements without renderable solid geometry and elements above
    ///     the triangle cap do not produce synthetic boxes: the viewer must show real shapes only.
    ///     Their BI rows are still exported.
    /// </summary>
    private static BiGeometryItem? ReadGeometry(Element element, View activeView, string guid, out string reason)
    {
        reason = "noMesh";
        var positions = new List<double>(1024);
        var includeCurves = IsRailingRelatedElement(element);
        try
        {
            var options = new Options
            {
                ComputeReferences = false,
                IncludeNonVisibleObjects = false,
                // Setting Options.DetailLevel explicitly would disable view-specific geometry.
                // With View set, Revit applies the view's own detail level and cut/section-box
                // clipping exactly as displayed on the export view.
                View = activeView
            };
            if (!CollectGeometry(element.get_Geometry(options), positions, 0, includeCurves))
            {
                reason = "geometryLimit";
                positions.Clear();
            }
        }
        catch (Exception)
        {
            reason = "readError";
            positions.Clear();
        }

        // View-specific geometry of a continuous rail can still be empty (for example a rail
        // outside the view detail). Its own path is real element geometry, not the parent railing's
        // floor trajectory, and is used only as a curve fallback for that rail element.
        if (includeCurves && positions.Count == 0 && element is ContinuousRail rail)
        {
            try
            {
                AppendContinuousRail(rail, positions);
            }
            catch (Exception)
            {
                // Missing railing curves do not abort the export of its row or dependent parts.
            }
        }

        if (positions.Count >= 9 && positions.Count % 9 == 0)
            return new BiGeometryItem { Guid = guid, Positions = positions.ToArray() };
        return null;
    }

    private static bool CollectGeometry(GeometryElement? geometry, List<double> positions, int depth, bool includeCurves)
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
                    if (!CollectGeometry(instance.GetInstanceGeometry(), positions, depth + 1, includeCurves)) return false;
                    break;
                case Curve curve:
                    if (includeCurves && !AppendCurveTube(curve, positions)) return false;
                    break;
                case PolyLine polyLine:
                    if (includeCurves && !AppendPolylineTube(polyLine.GetCoordinates(), positions)) return false;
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

    private static void AppendContinuousRail(ContinuousRail? rail, List<double> positions)
    {
        if (rail is null) return;
        AppendCurveSet(rail.GetPath(), positions);
        AppendCurveSet(rail.GetStartExtensionPath(), positions);
        AppendCurveSet(rail.GetEndExtensionPath(), positions);
    }

    private static void AppendCurveSet(IEnumerable<Curve>? curves, List<double> positions)
    {
        if (curves is null) return;
        foreach (var curve in curves)
        {
            if (!AppendCurveTube(curve, positions)) return;
        }
    }

    private static bool AppendCurveTube(Curve? curve, List<double> positions)
    {
        if (curve is null) return true;
        try
        {
            return AppendPolylineTube(curve.Tessellate(), positions);
        }
        catch (Exception)
        {
            // A degenerate curve is skipped; other curves of the railing remain visible.
            return true;
        }
    }

    private static bool AppendPolylineTube(IList<XYZ>? points, List<double> positions)
    {
        if (points is null || points.Count < 2) return true;
        for (var index = 1; index < points.Count; index++)
        {
            if (!AppendTubeSegment(points[index - 1], points[index], positions)) return false;
        }

        return true;
    }

    /// <summary>
    ///     Appends a closed six-sided prism between two curve points. The viewer protocol accepts
    ///     triangles only; thin prisms preserve the path of a rail/baluster instead of replacing it
    ///     with a bounding box. Coordinates are converted from Revit feet to metres.
    /// </summary>
    private static bool AppendTubeSegment(XYZ start, XYZ end, List<double> positions)
    {
        var ax = start.X * FeetToMeters;
        var ay = start.Y * FeetToMeters;
        var az = start.Z * FeetToMeters;
        var dx = end.X * FeetToMeters - ax;
        var dy = end.Y * FeetToMeters - ay;
        var dz = end.Z * FeetToMeters - az;
        var length = Math.Sqrt(dx * dx + dy * dy + dz * dz);
        if (length < 0.001d) return true;
        if (positions.Count + TubeSides * 18L > MaxGeometryDoubles) return false;

        dx /= length;
        dy /= length;
        dz /= length;
        var referenceX = Math.Abs(dz) > 0.9d ? 1d : 0d;
        var referenceZ = Math.Abs(dz) > 0.9d ? 0d : 1d;
        var normal1X = dy * referenceZ - dz * 0d;
        var normal1Y = dz * referenceX - dx * referenceZ;
        var normal1Z = dx * 0d - dy * referenceX;
        var normal1Length = Math.Sqrt(normal1X * normal1X + normal1Y * normal1Y + normal1Z * normal1Z);
        normal1X /= normal1Length;
        normal1Y /= normal1Length;
        normal1Z /= normal1Length;
        var normal2X = dy * normal1Z - dz * normal1Y;
        var normal2Y = dz * normal1X - dx * normal1Z;
        var normal2Z = dx * normal1Y - dy * normal1X;

        var ringStart = new double[TubeSides * 3];
        var ringEnd = new double[TubeSides * 3];
        for (var side = 0; side < TubeSides; side++)
        {
            var angle = 2d * Math.PI * side / TubeSides;
            var cosine = Math.Cos(angle);
            var sine = Math.Sin(angle);
            var offsetX = TubeRadiusMeters * (cosine * normal1X + sine * normal2X);
            var offsetY = TubeRadiusMeters * (cosine * normal1Y + sine * normal2Y);
            var offsetZ = TubeRadiusMeters * (cosine * normal1Z + sine * normal2Z);
            var offset = side * 3;
            ringStart[offset] = ax + offsetX;
            ringStart[offset + 1] = ay + offsetY;
            ringStart[offset + 2] = az + offsetZ;
            ringEnd[offset] = ax + dx * length + offsetX;
            ringEnd[offset + 1] = ay + dy * length + offsetY;
            ringEnd[offset + 2] = az + dz * length + offsetZ;
        }

        for (var side = 0; side < TubeSides; side++)
        {
            var next = (side + 1) % TubeSides;
            AppendPoint(positions, ringStart, side);
            AppendPoint(positions, ringStart, next);
            AppendPoint(positions, ringEnd, side);
            AppendPoint(positions, ringStart, next);
            AppendPoint(positions, ringEnd, next);
            AppendPoint(positions, ringEnd, side);
        }

        return true;
    }

    private static void AppendPoint(List<double> positions, double[] ring, int side)
    {
        var offset = side * 3;
        positions.Add(ring[offset]);
        positions.Add(ring[offset + 1]);
        positions.Add(ring[offset + 2]);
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
            if (element is Room room) return room.Area > 0;
            // Curve/sketch/datum/spatial elements are not physical model geometry. They used to
            // dominate the viewer as thousands of meaningless bounding boxes.
            if (element is CurveElement || element is Sketch || element is BasePoint
                || element is ReferencePoint || element is Level || element is Grid
                || element is Space || element is Area || element is Opening)
            {
                return false;
            }

            var category = element.Category;
            if (category is null) return false;
            var categoryId = category.Id.ToLong();
            // Railing systems have no material quantities, so the generic physical-category check
            // below excluded every railing and all of its rails/balusters from the export.
            if (element is Railing || IsRailingCategory(categoryId))
                return categoryId != (long)BuiltInCategory.OST_ProjectInformation;
            if (category.CategoryType != CategoryType.Model) return false;
            // Solid model categories have material quantities. Auxiliary graphics categories
            // (sketches, zone boundaries, camera/light lines, sheets, legends) do not.
            if (!category.HasMaterialQuantities) return false;
            return categoryId != (long)BuiltInCategory.OST_ProjectInformation;
        }
        catch (Exception)
        {
            return false;
        }
    }

    private static bool IsRailingRelatedElement(Element element)
    {
        try
        {
            if (element is Railing || element is ContinuousRail) return true;
            var category = element.Category;
            return category is not null && IsRailingCategory(category.Id.ToLong());
        }
        catch (Exception)
        {
            return false;
        }
    }

    /// <summary>
    ///     Built-in categories of classic and Revit 2022+ railing systems and their component
    ///     subelements. These categories are rendered as physical geometry but report
    ///     HasMaterialQuantities == false, which is why they need an explicit allow-list.
    /// </summary>
    private static bool IsRailingCategory(long categoryId) =>
        categoryId == (long)BuiltInCategory.OST_Railings
        || categoryId == (long)BuiltInCategory.OST_StairsRailing
        || categoryId == (long)BuiltInCategory.OST_StairsRailingBaluster
        || categoryId == (long)BuiltInCategory.OST_StairsRailingRail
        || categoryId == (long)BuiltInCategory.OST_RailingSystem
        || categoryId == (long)BuiltInCategory.OST_RailingSystemSegment
        || categoryId == (long)BuiltInCategory.OST_RailingSystemPost
        || categoryId == (long)BuiltInCategory.OST_RailingSystemBaluster
        || categoryId == (long)BuiltInCategory.OST_RailingSystemPanel
        || categoryId == (long)BuiltInCategory.OST_RailingSystemHardware
        || categoryId == (long)BuiltInCategory.OST_RailingSystemHandRail
        || categoryId == (long)BuiltInCategory.OST_RailingSystemHandRailBracket
        || categoryId == (long)BuiltInCategory.OST_RailingSystemTopRail
        || categoryId == (long)BuiltInCategory.OST_RailingSystemRail
        || categoryId == (long)BuiltInCategory.OST_RailingSystemTermination
        || categoryId == (long)BuiltInCategory.OST_RailingSystemTransition
        || categoryId == (long)BuiltInCategory.OST_RailingTopRail
        || categoryId == (long)BuiltInCategory.OST_RailingHandRail
        || categoryId == (long)BuiltInCategory.OST_RailingSupport
        || categoryId == (long)BuiltInCategory.OST_RailingTermination;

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
