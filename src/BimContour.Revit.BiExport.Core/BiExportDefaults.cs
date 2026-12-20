namespace BimContour.Revit.BiExport.Core;

/// <summary>Default connection settings shared by the add-in and its protocol tests.</summary>
public static class BiExportDefaults
{
    /// <summary>
    ///     BimContour Storage listens on 8788 by default. The BI server (8790) is a reader of the
    ///     storage and intentionally has no upload API, so it must never be the default target.
    /// </summary>
    public const string StorageServerUrl = "http://127.0.0.1:8788";

    public const int BatchSize = 250;
}
