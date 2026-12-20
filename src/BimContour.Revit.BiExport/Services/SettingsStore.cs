using System;
using System.IO;
using System.Text.Json;

namespace BimContour.Revit.BiExport.Services;

/// <summary>
///     Persists <see cref="AppSettings" /> in C:\Users\Public\Documents\BimContour\BiExport.
///     A missing or corrupted file falls back to defaults instead of blocking the plugin.
/// </summary>
public sealed class SettingsStore
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };
    private readonly object _lock = new();

    public SettingsStore()
    {
        var documents = Environment.GetFolderPath(Environment.SpecialFolder.CommonDocuments);
        if (string.IsNullOrWhiteSpace(documents))
            documents = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Documents");
        DirectoryPath = Path.Combine(documents, "BimContour", "BiExport");
        FilePath = Path.Combine(DirectoryPath, "settings.json");
    }

    public string DirectoryPath { get; }

    public string FilePath { get; }

    public AppSettings Load()
    {
        lock (_lock)
        {
            try
            {
                if (!File.Exists(FilePath)) return new AppSettings();
                var settings = JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(FilePath)) ?? new AppSettings();
                Normalize(settings);
                return settings;
            }
            catch (Exception)
            {
                return new AppSettings();
            }
        }
    }

    public void Save(AppSettings settings)
    {
        if (settings is null) throw new ArgumentNullException(nameof(settings));
        lock (_lock)
        {
            Normalize(settings);
            Directory.CreateDirectory(DirectoryPath);
            var temp = FilePath + ".tmp";
            File.WriteAllText(temp, JsonSerializer.Serialize(settings, JsonOptions));
            File.Move(temp, FilePath, true);
        }
    }

    private static void Normalize(AppSettings settings)
    {
        if (string.IsNullOrWhiteSpace(settings.ServerUrl)) settings.ServerUrl = AppSettings.DefaultServerUrl;
        if (settings.BatchSize < 1 || settings.BatchSize > 5000) settings.BatchSize = AppSettings.DefaultBatchSize;
        settings.UploadToken ??= string.Empty;
        if (settings.WindowWidth < 700 || double.IsNaN(settings.WindowWidth)) settings.WindowWidth = 980;
        if (settings.WindowHeight < 500 || double.IsNaN(settings.WindowHeight)) settings.WindowHeight = 720;
    }
}
