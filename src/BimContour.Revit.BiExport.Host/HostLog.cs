using System;
using System.IO;
using System.Text;

namespace BimContour.Revit.BiExport.Host;

/// <summary>Diagnostics of the stable host loader, written next to the module log.</summary>
internal static class HostLog
{
    private static readonly object Sync = new();

    public static void Write(string message)
    {
        try
        {
            var documents = Environment.GetFolderPath(Environment.SpecialFolder.CommonDocuments);
            if (string.IsNullOrWhiteSpace(documents))
                documents = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Documents");
            var directory = Path.Combine(documents, "BimContour", "BiExport", "logs");
            Directory.CreateDirectory(directory);
            lock (Sync)
            {
                File.AppendAllText(
                    Path.Combine(directory, "exporter.log"),
                    "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "] Host: " + message + Environment.NewLine,
                    Encoding.UTF8);
            }
        }
        catch (Exception)
        {
            // Diagnostics must never break Revit.
        }
    }
}
