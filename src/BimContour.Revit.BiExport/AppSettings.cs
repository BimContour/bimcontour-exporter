namespace BimContour.Revit.BiExport;

/// <summary>
///     Plugin settings persisted in C:\Users\Public\Documents\BimContour\BiExport\settings.json:
///     window geometry, BimContour Storage address, optional upload token, chunk size and whether
///     viewer geometry is exported.
/// </summary>
public sealed class AppSettings
{
    /// <summary>Default local BimContour BI server address.</summary>
    public const string DefaultServerUrl = "http://127.0.0.1:8790";

    /// <summary>Default number of element rows in one chunk (keeps JSON bodies small).</summary>
    public const int DefaultBatchSize = 250;

    /// <summary>Address of the BimContour BI backend, without the /api suffix.</summary>
    public string ServerUrl { get; set; } = DefaultServerUrl;

    /// <summary>
    ///     Optional token matching BIMCONTOUR_UPLOAD_TOKEN on the server. Empty means the local
    ///     server accepts uploads without authorization.
    /// </summary>
    public string UploadToken { get; set; } = string.Empty;

    /// <summary>Number of element rows sent in one PUT chunk request.</summary>
    public int BatchSize { get; set; } = DefaultBatchSize;

    /// <summary>Export tessellated geometry (or bounds fallback) for BimContour Viewer.</summary>
    public bool ExportGeometry { get; set; } = true;

    public double WindowWidth { get; set; } = 980;

    public double WindowHeight { get; set; } = 720;

    public double? WindowLeft { get; set; }

    public double? WindowTop { get; set; }
}
