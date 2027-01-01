using System.Collections.Generic;

namespace BimContour.Revit.BiExport.Core;

/// <summary>Request that opens a new upload session on the BimContour BI server.</summary>
public sealed class BiExportStartRequest
{
    public int SchemaVersion { get; set; } = 1;

    public BiModelManifest Model { get; set; } = new();

    public BiDocumentManifest Document { get; set; } = new();

    public BiClientManifest Client { get; set; } = new();
}

/// <summary>Identity and display data of the exported Revit model.</summary>
public sealed class BiModelManifest
{
    public string Name { get; set; } = string.Empty;

    /// <summary>Stable project identity (ProjectGuid). Repeated exports create new versions.</summary>
    public string ExternalId { get; set; } = string.Empty;

    public string FileName { get; set; } = string.Empty;
}

/// <summary>Non-secret information about the Revit document for the upload audit.</summary>
public sealed class BiDocumentManifest
{
    public string Title { get; set; } = string.Empty;

    public string Path { get; set; } = string.Empty;

    public string RevitVersion { get; set; } = string.Empty;

    /// <summary>Name of the active view whose visible elements were exported.</summary>
    public string ActiveView { get; set; } = string.Empty;
}

/// <summary>Version of the exporting plugin.</summary>
public sealed class BiClientManifest
{
    public string Name { get; set; } = "BimContour.Revit.BiExport";

    public string Version { get; set; } = string.Empty;
}

/// <summary>Session returned by POST /api/bimcontour/exports and GET .../exports/:id.</summary>
public sealed class BiExportSession
{
    public string ExportId { get; set; } = string.Empty;

    public string VersionId { get; set; } = string.Empty;

    public string State { get; set; } = string.Empty;

    public string ModelId { get; set; } = string.Empty;

    public string? ModelName { get; set; }

    public int? VersionIndex { get; set; }

    public int Chunks { get; set; }

    public int Rows { get; set; }

    public int Elements { get; set; }

    public int Fields { get; set; }

    public int GeometryElements { get; set; }

    public string? CompletedAt { get; set; }

    public string? Error { get; set; }
}

/// <summary>Answer of PUT /api/bimcontour/exports/:id/chunks/:index.</summary>
public sealed class BiChunkResult
{
    public string ExportId { get; set; } = string.Empty;

    public string VersionId { get; set; } = string.Empty;

    public int Index { get; set; }

    public int Rows { get; set; }

    public int TotalRows { get; set; }

    public int Chunks { get; set; }

    public string State { get; set; } = string.Empty;
}

/// <summary>Request of POST /api/bimcontour/exports/:id/complete.</summary>
public sealed class BiExportCompleteRequest
{
    /// <summary>Number of distinct shapes sent. Omitted by legacy clients.</summary>
    public int? GeometryExpected { get; set; }

    public int ElementCount { get; set; }

    public int Chunks { get; set; }

    public Dictionary<string, object?>? Metadata { get; set; }
}

/// <summary>Answer of PUT /api/exports/:id/geometry.</summary>
public sealed class BiGeometryResult
{
    public string ExportId { get; set; } = string.Empty;

    public string VersionId { get; set; } = string.Empty;

    public int Received { get; set; }

    public int GeometryElements { get; set; }

    public string State { get; set; } = string.Empty;
}

/// <summary>One element's geometry for BimContour Viewer: a mesh and/or bounds box, in metres.</summary>
public sealed class BiGeometryItem
{
    public string Guid { get; set; } = string.Empty;

    /// <summary>Flat triangle vertex stream: x,y,z per vertex, three vertices per triangle.</summary>
    public double[]? Positions { get; set; }

    /// <summary>Optional triangle indices into Positions (0-based vertices).</summary>
    public int[]? Indices { get; set; }

    /// <summary>Axis-aligned bounds box in metres when no mesh is exported for the element.</summary>
    public BiGeometryBounds? Bounds { get; set; }
}

/// <summary>Axis-aligned bounding box in model metres (Revit X/Y/Z).</summary>
public sealed class BiGeometryBounds
{
    public double[] Min { get; set; } = Array.Empty<double>();

    public double[] Max { get; set; } = Array.Empty<double>();
}

/// <summary>A row as sent to the server and stored in the BI data set.</summary>
public sealed class BiElementRow : Dictionary<string, object?>
{
    public BiElementRow() : base(System.StringComparer.Ordinal)
    {
    }
}
