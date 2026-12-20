using System;
using System.IO;
using System.Reflection;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace BimContour.Export.Revit.External;

/// <summary>
///     Opens the BimContour Storage exporter. The upload UI and the HTTP protocol live in
///     BimContour.Revit.BiExport / .Core and ship next to this assembly; loading it on demand keeps
///     the legacy export tree independent from the current BimContour Storage client.
/// </summary>
[Transaction(TransactionMode.Manual)]
[Regeneration(RegenerationOption.Manual)]
public class BimContourStorageExCommand : IExternalCommand
{
    private const string ModuleAssemblyName = "BimContour.Revit.BiExport";
    private const string ModuleTypeName = "BimContour.Revit.BiExport.BiExportAddin";

    public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
    {
        try
        {
            var assemblyDirectory = Path.GetDirectoryName(typeof(BimContourStorageExCommand).Assembly.Location);
            if (string.IsNullOrEmpty(assemblyDirectory))
            {
                throw new InvalidOperationException("Не удалось определить каталог плагина.");
            }

            var modulePath = Path.Combine(assemblyDirectory, ModuleAssemblyName + ".dll");
            if (!File.Exists(modulePath))
            {
                throw new FileNotFoundException(
                    "Не найден модуль выгрузки BimContour Storage. Пересоберите плагин: " + modulePath,
                    modulePath);
            }

            var moduleAssembly = Assembly.LoadFrom(modulePath);
            var entryType = moduleAssembly.GetType(ModuleTypeName, throwOnError: true);
            var entryPoint = Activator.CreateInstance(entryType);
            entryType.GetMethod("Start", BindingFlags.Instance | BindingFlags.Public)
                .Invoke(entryPoint, new object[] { commandData.Application });
            return Result.Succeeded;
        }
        catch (Exception exception)
        {
            var root = exception is TargetInvocationException && exception.InnerException != null
                ? exception.InnerException
                : exception;
            message = "Не удалось открыть выгрузку в BimContour Storage: " + root.Message;
            TaskDialog.Show("BimContour Exporter", message);
            return Result.Failed;
        }
    }
}

/// <summary>BimContour Storage is local/self-hosted; its button must not depend on bimcontour login.</summary>
public class BimContourStorageCommandEnabler : IExternalCommandAvailability
{
    public bool IsCommandAvailable(UIApplication applicationData, CategorySet selectedCategories) => true;
}
