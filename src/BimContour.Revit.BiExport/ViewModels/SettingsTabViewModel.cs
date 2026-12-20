using System.Globalization;
using BimContour.Revit.BiExport.Core;
using BimContour.Revit.BiExport.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BimContour.Revit.BiExport.ViewModels;

/// <summary>«Настройки» tab: server address, optional upload token, chunk size and geometry option.</summary>
public sealed partial class SettingsTabViewModel : ObservableObject
{
    private readonly SettingsStore _settingsStore;

    [ObservableProperty] private string _serverUrl = AppSettings.DefaultServerUrl;
    [ObservableProperty] private string _uploadToken = string.Empty;
    [ObservableProperty] private string _batchSizeText = AppSettings.DefaultBatchSize.ToString(CultureInfo.InvariantCulture);
    [ObservableProperty] private bool _exportGeometry = true;
    [ObservableProperty] private string _statusMessage = string.Empty;
    [ObservableProperty] private bool _isStatusError;

    public SettingsTabViewModel(SettingsStore settingsStore)
    {
        _settingsStore = settingsStore;
    }

    /// <summary>Loads saved settings into the fields (window open).</summary>
    public void Initialize()
    {
        var settings = _settingsStore.Load();
        ServerUrl = string.IsNullOrWhiteSpace(settings.ServerUrl) ? AppSettings.DefaultServerUrl : settings.ServerUrl;
        UploadToken = settings.UploadToken ?? string.Empty;
        BatchSizeText = settings.BatchSize.ToString(CultureInfo.InvariantCulture);
        ExportGeometry = settings.ExportGeometry;
        StatusMessage = string.Empty;
        IsStatusError = false;
    }

    [RelayCommand]
    private void Save()
    {
        if (!BiExportClient.TryNormalizeServerUrl(ServerUrl, out var normalized, out var error))
        {
            SetStatus(error, true);
            return;
        }

        if (!int.TryParse(BatchSizeText.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var batch)
            || batch < 1 || batch > 5000)
        {
            SetStatus("Размер порции — целое число от 1 до 5000 элементов.", true);
            return;
        }

        var settings = _settingsStore.Load();
        settings.ServerUrl = normalized!.AbsoluteUri.TrimEnd('/');
        settings.UploadToken = UploadToken.Trim();
        settings.BatchSize = batch;
        settings.ExportGeometry = ExportGeometry;
        try
        {
            _settingsStore.Save(settings);
        }
        catch (Exception exception)
        {
            SetStatus("Не удалось сохранить настройки: " + exception.Message, true);
            return;
        }

        ServerUrl = settings.ServerUrl;
        BatchSizeText = batch.ToString(CultureInfo.InvariantCulture);
        SetStatus("Настройки сохранены.", false);
    }

    private void SetStatus(string message, bool isError)
    {
        StatusMessage = message;
        IsStatusError = isError;
    }
}
