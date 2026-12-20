using BimContour.Revit.BiExport.Core;

namespace BimContour.Revit.BiExport;

/// <summary>
///     Plugin settings persisted in C:\Users\Public\Documents\BimContour\BiExport\settings.json:
///     window geometry, BimContour Storage address, optional upload token, chunk size and whether
///     viewer geometry is exported.
/// </summary>
public sealed class AppSettings
{
    /// <summary>Default local BimContour Storage address.</summary>
    public const string DefaultServerUrl = BiExportDefaults.StorageServerUrl;

    /// <summary>Default number of element rows in one chunk (keeps JSON bodies small).</summary>
    public const int DefaultBatchSize = BiExportDefaults.BatchSize;

    /// <summary>Address of the BimContour Storage service, without the /api suffix.</summary>
    public string ServerUrl { get; set; } = DefaultServerUrl;

    /// <summary>
    ///     Optional token matching BIMCONTOUR_STORAGE_TOKEN on the server. Empty means the local
    ///     server accepts uploads without authorization.
    /// </summary>
    public string UploadToken { get; set; } = string.Empty;

    /// <summary>Number of element rows sent in one PUT chunk request.</summary>
    public int BatchSize { get; set; } = DefaultBatchSize;

    /// <summary>Export tessellated geometry (or bounds fallback) for BimContour Viewer.</summary>
    public bool ExportGeometry { get; set; } = true;

    public double WindowWidth { get; set; } = 1100;

    public double WindowHeight { get; set; } = 740;

    public double? WindowLeft { get; set; }

    public double? WindowTop { get; set; }
}
