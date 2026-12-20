using System;
using System.IO;
using System.Text;

namespace BimContour.Revit.BiExport.Services;

/// <summary>
///     Small append-only diagnostic log next to settings.json. Startup and ribbon failures happen
///     before any view model exists and are otherwise invisible in Revit, so they are written here.
/// </summary>
public static class ExporterLog
{
    private static readonly object Sync = new();

    public static string LogPath
    {
        get
        {
            var documents = Environment.GetFolderPath(Environment.SpecialFolder.CommonDocuments);
            if (string.IsNullOrWhiteSpace(documents))
                documents = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Documents");
            return Path.Combine(documents, "BimContour", "BiExport", "logs", "exporter.log");
        }
    }

    public static void Write(string message)
    {
        try
        {
            var path = LogPath;
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            var line = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "] " + message + Environment.NewLine;
            lock (Sync)
            {
                File.AppendAllText(path, line, Encoding.UTF8);
            }
        }
        catch (Exception)
        {
            // Diagnostics must never break Revit startup.
        }
    }
}
