using Autodesk.Revit.UI;
using BimContour.Revit.BiExport.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BimContour.Revit.BiExport.ViewModels;

/// <summary>Main window view model: owns the two tabs and the instruction command.</summary>
public sealed partial class MainViewModel : ObservableObject
{
    private readonly InstructionLauncher _instruction;

    public MainViewModel(
        ExportTabViewModel export,
        SettingsTabViewModel settings,
        InstructionLauncher instruction)
    {
        Export = export;
        Settings = settings;
        _instruction = instruction;
    }

    public ExportTabViewModel Export { get; }

    public SettingsTabViewModel Settings { get; }

    /// <summary>Binds both tabs to the active Revit document.</summary>
    public void Initialize(UIApplication uiApplication)
    {
        Settings.Initialize();
        Export.Initialize(uiApplication);
    }

    [RelayCommand]
    private void OpenInstruction() => _instruction.Open();
}
