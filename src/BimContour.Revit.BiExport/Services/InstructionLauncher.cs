using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;

namespace BimContour.Revit.BiExport.Services;

/// <summary>Opens the bundled HTML instruction in the default browser.</summary>
public sealed class InstructionLauncher
{
    public void Open()
    {
        var directory = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? string.Empty;
        var local = Path.Combine(directory, "docs-for-user", "guide.html");
        var target = File.Exists(local)
            ? local
            : "https://github.com/BimContour/bimcontour-exporter#readme";
        try
        {
            Process.Start(new ProcessStartInfo(target) { UseShellExecute = true });
        }
        catch (Exception)
        {
            // Opening the browser is best-effort; the window stays usable.
        }
    }
}
