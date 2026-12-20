using Autodesk.Revit.UI;

namespace BimContour.Revit.BiExport.Contracts;

/// <summary>
///     Stable contract between the installed host add-in and the hot-reloadable exporter module.
///     The interface lives in this never-stamped assembly, so a module loaded from a new stamped
///     build binds to the same type identity as the already running host.
/// </summary>
public interface IBiExportAddin
{
    /// <summary>Version of the loaded exporter module (for diagnostics and the ribbon tooltip).</summary>
    string Version { get; }

    /// <summary>Starts the exporter UI/services for the given Revit session.</summary>
    void Start(UIApplication application);

    /// <summary>Stops the module before revit exits or before a newer hot-reloaded build replaces it.</summary>
    void Stop();
}
