using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;

namespace BimContour.Revit.BiExport.Core;

/// <summary>Error returned by the BimContour BI upload API.</summary>
public sealed class BiExportApiException : Exception
{
    public BiExportApiException(string message, HttpStatusCode statusCode, string? code)
        : base(message)
    {
        StatusCode = statusCode;
        Code = code;
    }

    public HttpStatusCode StatusCode { get; }

    public string? Code { get; }
}

/// <summary>
///     HTTP client of the BimContour BI upload protocol:
///     start session → chunks → complete (or abort). Works with any HttpClient, so the protocol
///     can be tested without Revit or a live server.
/// </summary>
public sealed class BiExportClient
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    private readonly HttpClient _http;
    private readonly Uri _exportsCollection;
    private readonly Uri _exportsRoot;
    private readonly string? _uploadToken;

    public BiExportClient(HttpClient httpClient, Uri serverUri, string? uploadToken = null)
    {
        _http = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        if (serverUri is null) throw new ArgumentNullException(nameof(serverUri));
        _uploadToken = uploadToken is null || string.IsNullOrWhiteSpace(uploadToken) ? null : uploadToken.Trim();
        _exportsCollection = new Uri(serverUri.AbsoluteUri.TrimEnd('/') + "/api/exports");
        _exportsRoot = new Uri(_exportsCollection.AbsoluteUri + "/");
    }

    /// <summary>
    ///     Normalizes the server address from the plugin settings. Accepts the server root
    ///     (<c>http://127.0.0.1:8788</c>) and the same address with a trailing slash or <c>/api</c>.
    /// </summary>
    public static bool TryNormalizeServerUrl(string? value, out Uri? serverUri, out string error)
    {
        serverUri = null;
        error = string.Empty;
        var text = (value ?? string.Empty).Trim();
        if (text.Length == 0)
        {
            error = "Укажите адрес BimContour Storage, например http://127.0.0.1:8788.";
            return false;
        }

        if (!Uri.TryCreate(text, UriKind.Absolute, out var parsed) || parsed is null
            || (parsed.Scheme != Uri.UriSchemeHttp && parsed.Scheme != Uri.UriSchemeHttps))
        {
            error = "Адрес сервера должен быть полным http(s)-адресом, например http://127.0.0.1:8788.";
            return false;
        }

        var root = parsed.GetLeftPart(UriPartial.Path).TrimEnd('/');
        if (root.EndsWith("/api", StringComparison.OrdinalIgnoreCase))
            root = root.Substring(0, root.Length - 4);
        if (!Uri.TryCreate(root + "/", UriKind.Absolute, out serverUri))
        {
            error = "Некорректный адрес BimContour Storage.";
            return false;
        }

        return true;
    }

    public Task<BiExportSession> StartExportAsync(
        BiExportStartRequest request,
        CancellationToken cancellationToken = default) =>
        SendAsync<BiExportSession>(HttpMethod.Post, _exportsCollection, request, cancellationToken);

    public Task<BiChunkResult> UploadChunkAsync(
        string exportId,
        int index,
        IReadOnlyList<Dictionary<string, object?>> rows,
        CancellationToken cancellationToken = default)
    {
        var uri = new Uri(
            _exportsRoot,
            Uri.EscapeDataString(exportId) + "/chunks/" + index.ToString(CultureInfo.InvariantCulture));
        return SendAsync<BiChunkResult>(HttpMethod.Put, uri, new ChunkPayload { Rows = rows }, cancellationToken);
    }

    public Task<BiExportSession> CompleteExportAsync(
        string exportId,
        BiExportCompleteRequest request,
        CancellationToken cancellationToken = default)
    {
        var uri = new Uri(_exportsRoot, Uri.EscapeDataString(exportId) + "/complete");
        return SendAsync<BiExportSession>(HttpMethod.Post, uri, request, cancellationToken);
    }

    /// <summary>
    ///     Uploads a batch of viewer geometry (triangulated meshes and/or bounds boxes, metres).
    ///     May be called repeatedly before CompleteExportAsync; items are keyed by element GUID.
    /// </summary>
    public Task<BiGeometryResult> UploadGeometryAsync(
        string exportId,
        IReadOnlyList<BiGeometryItem> items,
        CancellationToken cancellationToken = default)
    {
        var uri = new Uri(_exportsRoot, Uri.EscapeDataString(exportId) + "/geometry");
        return SendAsync<BiGeometryResult>(
            HttpMethod.Put,
            uri,
            new GeometryPayload { Items = items },
            cancellationToken);
    }

    public Task<BiExportSession> GetExportAsync(string exportId, CancellationToken cancellationToken = default)
    {
        var uri = new Uri(_exportsRoot, Uri.EscapeDataString(exportId));
        return SendAsync<BiExportSession>(HttpMethod.Get, uri, null, cancellationToken);
    }

    public Task<BiExportSession> AbortExportAsync(string exportId, CancellationToken cancellationToken = default)
    {
        var uri = new Uri(_exportsRoot, Uri.EscapeDataString(exportId));
        return SendAsync<BiExportSession>(HttpMethod.Delete, uri, null, cancellationToken);
    }

    private async Task<T> SendAsync<T>(
        HttpMethod method,
        Uri uri,
        object? body,
        CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(method, uri);
        if (body is not null)
        {
            var json = JsonSerializer.Serialize(body, body.GetType(), JsonOptions);
            request.Content = new StringContent(json, Encoding.UTF8, "application/json");
        }

        if (_uploadToken is not null)
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _uploadToken);

        using var response = await _http
            .SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken)
            .ConfigureAwait(false);
        var text = await response.Content.ReadAsStringAsync().ConfigureAwait(false);

        if (!response.IsSuccessStatusCode)
            throw CreateApiException(response.StatusCode, text);

        try
        {
            var result = JsonSerializer.Deserialize<T>(text, JsonOptions);
            if (result is null)
                throw new JsonException("Пустой ответ сервера.");
            return result;
        }
        catch (JsonException exception)
        {
            throw new BiExportApiException(
                "Сервер BimContour BI вернул некорректный ответ: " + exception.Message,
                response.StatusCode,
                "bad_response");
        }
    }

    private static BiExportApiException CreateApiException(HttpStatusCode statusCode, string body)
    {
        string? code = null;
        string? message = null;
        try
        {
            var envelope = JsonSerializer.Deserialize<ApiErrorEnvelope>(body, JsonOptions);
            code = envelope?.Error?.Code;
            message = envelope?.Error?.Message;
        }
        catch (JsonException)
        {
            // A proxy or an older server may answer with plain text; keep the HTTP status below.
        }

        var resolvedMessage = message ?? string.Empty;
        if (string.IsNullOrWhiteSpace(resolvedMessage))
            resolvedMessage = "Сервер BimContour Storage ответил HTTP " + ((int)statusCode).ToString(CultureInfo.InvariantCulture);
        if (!string.IsNullOrWhiteSpace(code)) resolvedMessage += " [" + code + "]";
        return new BiExportApiException(resolvedMessage, statusCode, code);
    }

    private sealed class ChunkPayload
    {
        public IReadOnlyList<Dictionary<string, object?>> Rows { get; set; } =
            Array.Empty<Dictionary<string, object?>>();
    }

    private sealed class GeometryPayload
    {
        public IReadOnlyList<BiGeometryItem> Items { get; set; } = Array.Empty<BiGeometryItem>();
    }

    private sealed class ApiErrorEnvelope
    {
        public ApiErrorBody? Error { get; set; }
    }

    private sealed class ApiErrorBody
    {
        public string? Code { get; set; }

        public string? Message { get; set; }
    }
}
