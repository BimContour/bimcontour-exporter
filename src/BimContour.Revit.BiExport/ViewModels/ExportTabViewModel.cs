using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Threading;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using BimContour.Revit.BiExport.Core;
using BimContour.Revit.BiExport.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;

namespace BimContour.Revit.BiExport.ViewModels;

/// <summary>
///     «Выгрузка» tab: reads the active Revit model and uploads it to BimContour Storage in
///     chunks (rows and optional geometry), then publishes the version with complete.
/// </summary>
public sealed partial class ExportTabViewModel : ObservableObject
{
    private const int ExtractionBatchSize = 100;
    private readonly SettingsStore _settingsStore;
    private readonly BiModelReader _reader;
    private readonly RevitTaskExecutor _revit;
    private readonly ILogger<ExportTabViewModel> _logger;
    private readonly Dispatcher _dispatcher = Dispatcher.CurrentDispatcher;
    private UIApplication? _uiApplication;
    private CancellationTokenSource? _cancellation;

    [ObservableProperty] private string _documentTitle = "Документ не открыт";
    [ObservableProperty] private string _documentPath = string.Empty;
    [ObservableProperty] private string _activeViewName = "Активный вид не определён";
    [ObservableProperty] private string _stage = "Готово к выгрузке";
    [ObservableProperty] private double _progressPercent;
    [ObservableProperty] private bool _isBusy;
    [ObservableProperty] private string _logText = string.Empty;
    [ObservableProperty] private string _statusMessage = string.Empty;
    [ObservableProperty] private bool _isStatusError;
    [ObservableProperty] private string _lastResultSummary = string.Empty;

    public ExportTabViewModel(
        SettingsStore settingsStore,
        BiModelReader reader,
        RevitTaskExecutor revit,
        ILogger<ExportTabViewModel> logger)
    {
        _settingsStore = settingsStore;
        _reader = reader;
        _revit = revit;
        _logger = logger;
    }

    public bool CanExport => !IsBusy;

    public bool CanCancel => IsBusy;

    partial void OnIsBusyChanged(bool value)
    {
        OnPropertyChanged(nameof(CanExport));
        OnPropertyChanged(nameof(CanCancel));
        ExportCommand.NotifyCanExecuteChanged();
        CancelCommand.NotifyCanExecuteChanged();
    }

    /// <summary>Refreshes the document summary when the ribbon button opens the window.</summary>
    public void Initialize(UIApplication uiApplication)
    {
        _uiApplication = uiApplication;
        if (IsBusy) return;
        var document = uiApplication.ActiveUIDocument?.Document;
        DocumentTitle = document is null ? "Документ не открыт" : BiModelReader.ModelName(document);
        DocumentPath = document is null
            ? "Откройте проект Revit, чтобы выгрузить модель."
            : string.IsNullOrWhiteSpace(document.PathName)
                ? "Документ ещё не сохранён — модель получит имя по заголовку окна Revit."
                : document.PathName;
        var activeView = uiApplication.ActiveUIDocument?.ActiveView;
        ActiveViewName = activeView is null
            ? "Активный вид не определён"
            : $"Только видимое на виде: {BiModelReader.DescribeActiveView(activeView)}";
        Stage = "Готово к выгрузке";
        ProgressPercent = 0;
        LogText = string.Empty;
        LastResultSummary = string.Empty;
        SetStatus(document is null ? "Нет активного документа Revit." : string.Empty, document is null);
    }

    [RelayCommand(CanExecute = nameof(CanExport))]
    private async Task ExportAsync()
    {
        if (IsBusy || _uiApplication is null) return;
        var document = _uiApplication.ActiveUIDocument?.Document;
        if (document is null)
        {
            SetStatus("Откройте проект Revit и повторите выгрузку.", true);
            return;
        }
        var activeView = _uiApplication.ActiveUIDocument?.ActiveView;
        try
        {
            BiModelReader.ValidateActiveView(activeView);
        }
        catch (Exception exception)
        {
            AppendLog("Проверка активного вида: " + exception.Message);
            SetStatus(exception.Message, true);
            return;
        }

        var settings = _settingsStore.Load();
        if (!BiExportClient.TryNormalizeServerUrl(settings.ServerUrl, out var serverUri, out var urlError))
        {
            SetStatus(urlError, true);
            return;
        }

        using var cancellation = new CancellationTokenSource();
        _cancellation = cancellation;
        var token = cancellation.Token;
        IsBusy = true;
        ProgressPercent = 0;
        LogText = string.Empty;
        LastResultSummary = string.Empty;
        SetStatus(string.Empty, false);
        AppendLog("Сервер BimContour Storage: " + serverUri);
        ActiveViewName = $"Только видимое на виде: {BiModelReader.DescribeActiveView(activeView)}";
        AppendLog("Активный вид: " + BiModelReader.DescribeActiveView(activeView) + ". Выгружаются только элементы, видимые на этом виде.");
        AppendLog("Геометрия извлекается в контексте активного вида Revit: учитываются сечения, секционный бокс и детализация вида.");

        using var http = new HttpClient { Timeout = TimeSpan.FromMinutes(5) };
        var client = new BiExportClient(http, serverUri!, settings.UploadToken);
        string? exportId = null;
        var completed = false;
        try
        {
            Stage = "Подготовка выгрузки…";
            var manifest = _reader.BuildManifest(document, activeView);
            var modelName = string.IsNullOrWhiteSpace(manifest.Model.Name) ? "Модель Revit" : manifest.Model.Name;
            AppendLog("Модель: " + modelName + " · " + manifest.Model.ExternalId);
            var session = await client.StartExportAsync(manifest, token).ConfigureAwait(true);
            exportId = session.ExportId;
            if (string.IsNullOrWhiteSpace(exportId)) throw new InvalidOperationException("Сервер не вернул идентификатор выгрузки.");
            AppendLog("Открыта сессия выгрузки: " + exportId);

            Stage = "Чтение элементов модели в Revit…";
            var extracted = await ExtractOnRevitThreadAsync(document, activeView!, session, modelName, settings.ExportGeometry, token).ConfigureAwait(true);
            foreach (var warning in extracted.Warnings) AppendLog("Предупреждение: " + warning);
            if (extracted.Rows.Count == 0)
                throw new InvalidOperationException("На активном виде " + BiModelReader.DescribeActiveView(activeView) + " нет видимых элементов категорий модели для выгрузки. Проверьте видимость категорий, фильтры, скрытые элементы и сечение.");
            AppendLog("Видимых элементов на виде: " + extracted.Rows.Count + " · геометрия: " + extracted.Geometry.Count + " элементов");
            ProgressPercent = 20;

            // ---- rows ---------------------------------------------------------
            var batchSize = Math.Clamp(settings.BatchSize, 1, 5000);
            var totalChunks = (int)Math.Ceiling(extracted.Rows.Count / (double)batchSize);
            for (var offset = 0; offset < extracted.Rows.Count; offset += batchSize)
            {
                token.ThrowIfCancellationRequested();
                var chunkIndex = offset / batchSize;
                var chunk = extracted.Rows.GetRange(offset, Math.Min(batchSize, extracted.Rows.Count - offset));
                Stage = "Отправка данных: порция " + (chunkIndex + 1) + " из " + totalChunks + "…";
                var index = chunkIndex;
                await UploadWithRetryAsync(() => client.UploadChunkAsync(exportId!, index, chunk, token), token).ConfigureAwait(true);
                ProgressPercent = 20 + 55d * (chunkIndex + 1) / totalChunks;
            }

            // ---- viewer geometry ---------------------------------------------
            if (settings.ExportGeometry && extracted.Geometry.Count > 0)
            {
                var batches = BuildGeometryBatches(extracted.Geometry);
                for (var index = 0; index < batches.Count; index++)
                {
                    token.ThrowIfCancellationRequested();
                    Stage = "Отправка геометрии: порция " + (index + 1) + " из " + batches.Count + "…";
                    var batch = batches[index];
                    await UploadWithRetryAsync(() => client.UploadGeometryAsync(exportId!, batch, token), token).ConfigureAwait(true);
                    ProgressPercent = 75 + 20d * (index + 1) / batches.Count;
                }

                AppendLog("Геометрия для BimContour Viewer: " + extracted.Geometry.Count + " элементов, порций " + batches.Count);
            }
            else if (!settings.ExportGeometry)
            {
                AppendLog("Передача геометрии отключена в настройках.");
            }

            // ---- publish version ---------------------------------------------
            Stage = "Завершение выгрузки…";
            var completeRequest = new BiExportCompleteRequest
            {
                GeometryExpected = extracted.Geometry.Count,
                ElementCount = extracted.Rows.Count,
                Chunks = totalChunks,
                Metadata = new Dictionary<string, object?>
                {
                    ["geometryExported"] = settings.ExportGeometry,
                    ["geometrySkips"] = extracted.GeometrySkips,
                    ["revitVersion"] = manifest.Document.RevitVersion,
                    ["activeView"] = manifest.Document.ActiveView,
                    ["scope"] = "active-view-visible-elements",
                    ["elementsRead"] = extracted.ElementsRead,
                    ["skippedElements"] = extracted.SkippedElements
                }
            };
            var result = await UploadWithRetryAsync(() => client.CompleteExportAsync(exportId!, completeRequest, token), token).ConfigureAwait(true);
            completed = true;
            ProgressPercent = 100;
            Stage = "Выгрузка завершена";
            LastResultSummary =
                "Модель «" + (result.ModelName ?? modelName) + "», версия " + result.VersionIndex
                + ": элементов " + result.Elements + ", полей " + result.Fields
                + ", геометрия " + result.GeometryElements + ". Вид: " + manifest.Document.ActiveView + ".";
            AppendLog("Готово. " + LastResultSummary);
            SetStatus("Выгрузка завершена. Выберите источник BimContour в BimContour BI и синхронизируйте модель.", false);
        }
        catch (OperationCanceledException)
        {
            Stage = "Выгрузка отменена";
            AppendLog("Выгрузка отменена пользователем.");
            SetStatus("Выгрузка отменена — незавершённая версия не опубликована.", false);
        }
        catch (Exception exception)
        {
            Stage = "Ошибка выгрузки";
            AppendLog("ОШИБКА: " + exception.Message);
            SetStatus(DescribeError(exception, serverUri!), true);
            _logger.LogError(exception, "BiExport: выгрузка модели не выполнена.");
        }
        finally
        {
            if (!completed && exportId is not null)
            {
                try
                {
                    using var abort = new CancellationTokenSource(TimeSpan.FromSeconds(10));
                    await client.AbortExportAsync(exportId, abort.Token).ConfigureAwait(true);
                    AppendLog("Незавершённая сессия отменена на сервере.");
                }
                catch (Exception exception)
                {
                    AppendLog("Не удалось отменить сессию на сервере: " + exception.Message);
                }
            }

            _cancellation = null;
            IsBusy = false;
        }
    }

    [RelayCommand(CanExecute = nameof(CanCancel))]
    private void Cancel()
    {
        if (!IsBusy) return;
        Stage = "Отмена выгрузки…";
        _cancellation?.Cancel();
    }

    /// <summary>
    ///     Revit API reads must happen in a valid Revit context. The extraction is split into small
    ///     batches, each posted through ExternalEvent and awaited by this UI-thread method. Between
    ///     batches the WPF dispatcher gets control back, so the progress bar and element counter
    ///     repaint live instead of freezing until the whole model has been read.
    /// </summary>
    private async Task<BiExtractionResult> ExtractOnRevitThreadAsync(
        Document document,
        View activeView,
        BiExportSession session,
        string modelName,
        bool exportGeometry,
        CancellationToken token)
    {
        Stage = "Определение состава элементов…";
        var plan = await RunOnRevitThreadAsync(() => _reader.PlanExtraction(document, activeView), token).ConfigureAwait(true);
        var total = plan.Total;
        ExporterLog.Write("Элементов к обработке: " + total);
        Stage = "Чтение элементов: 0 из " + total + "…";
        ProgressPercent = 5;
        var nextProgressLog = 1000;
        while (!plan.IsComplete)
        {
            token.ThrowIfCancellationRequested();
            await RunOnRevitThreadAsync(
                    () => _reader.ReadNextBatch(
                        plan,
                        session.VersionId,
                        session.ModelName ?? modelName,
                        exportGeometry,
                        ExtractionBatchSize,
                        token),
                    token)
                .ConfigureAwait(true);
            Stage = "Чтение элементов: " + plan.Processed + " из " + total + "…";
            ProgressPercent = total > 0 ? 5 + 15d * plan.Processed / total : 5;
            if (plan.Processed >= nextProgressLog || plan.IsComplete)
            {
                ExporterLog.Write("Прогресс чтения: " + plan.Processed + " из " + total);
                nextProgressLog = (plan.Processed / 1000 + 1) * 1000;
            }
        }

        return plan.Result;
    }

    private async Task<T> RunOnRevitThreadAsync<T>(Func<T> action, CancellationToken token)
    {
        var completion = new TaskCompletionSource<T>(TaskCreationOptions.RunContinuationsAsynchronously);
        using var registration = token.Register(() => completion.TrySetCanceled(token));
        _revit.Post(() =>
        {
            try
            {
                if (token.IsCancellationRequested)
                {
                    completion.TrySetCanceled(token);
                    return;
                }

                completion.TrySetResult(action());
            }
            catch (OperationCanceledException)
            {
                completion.TrySetCanceled(token);
            }
            catch (Exception exception)
            {
                completion.TrySetException(exception);
            }
        });
        return await completion.Task.ConfigureAwait(true);
    }

    /// <summary>Retries transient network failures and 5xx/429 answers three times.</summary>
    private static async Task<T> UploadWithRetryAsync<T>(Func<Task<T>> upload, CancellationToken token)
    {
        for (var attempt = 0; ; attempt++)
        {
            try
            {
                return await upload().ConfigureAwait(true);
            }
            catch (Exception exception) when (attempt < 2 && IsTransient(exception, token))
            {
                await Task.Delay(TimeSpan.FromMilliseconds(600 * (attempt + 1)), token).ConfigureAwait(true);
            }
        }
    }

    private static bool IsTransient(Exception exception, CancellationToken token)
    {
        if (token.IsCancellationRequested) return false;
        if (exception is HttpRequestException) return true;
        if (exception is TaskCanceledException) return true; // HttpClient timeout, not user cancel
        return exception is BiExportApiException api
            && ((int)api.StatusCode == 429 || (int)api.StatusCode >= 500);
    }

    private static string DescribeError(Exception exception, Uri serverUri) =>
        exception switch
        {
            HttpRequestException => "Нет связи с BimContour Storage (" + serverUri + "). Запустите сервис хранилища и проверьте адрес в настройках.",
            TaskCanceledException => "Превышен таймаут обращения к BimContour Storage (" + serverUri + ").",
            BiExportApiException api => api.Message,
            _ => exception.Message
        };

    private static List<List<BiGeometryItem>> BuildGeometryBatches(IReadOnlyList<BiGeometryItem> items)
    {
        // Keep each JSON body comfortably below the storage limit (32 MB). Coordinates dominate
        // the payload, so batches are limited by both element count and a number-of-values budget.
        const long maxValues = 700_000;
        const int maxItems = 200;
        var batches = new List<List<BiGeometryItem>>();
        var current = new List<BiGeometryItem>();
        long values = 0;
        foreach (var item in items)
        {
            var weight = (item.Positions?.LongLength ?? 0) + (item.Indices?.LongLength ?? 0) + 6;
            if (current.Count > 0 && (current.Count >= maxItems || values + weight > maxValues))
            {
                batches.Add(current);
                current = new List<BiGeometryItem>();
                values = 0;
            }

            current.Add(item);
            values += weight;
        }

        if (current.Count > 0) batches.Add(current);
        return batches;
    }

    private void AppendLog(string message)
    {
        ExporterLog.Write(message);
        if (!_dispatcher.CheckAccess())
        {
            _dispatcher.BeginInvoke(new Action(() => AppendLog(message)));
            return;
        }

        var line = "[" + DateTime.Now.ToString("HH:mm:ss") + "] " + message;
        LogText = string.IsNullOrEmpty(LogText) ? line : LogText + Environment.NewLine + line;
    }

    private void SetStatus(string message, bool isError)
    {
        if (!_dispatcher.CheckAccess())
        {
            _dispatcher.BeginInvoke(new Action(() => SetStatus(message, isError)));
            return;
        }

        StatusMessage = message;
        IsStatusError = isError;
    }
}
