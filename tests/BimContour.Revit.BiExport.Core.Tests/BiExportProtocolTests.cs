using System.Net;
using System.Text;
using System.Text.Json;
using BimContour.Revit.BiExport.Core;

namespace BimContour.Revit.BiExport.Core.Tests;

/// <summary>Field paths of the BI source follow the same Pars.* convention as Tangl.</summary>
public sealed class BiFieldNamesTests
{
    [Test]
    public async Task InstanceNameWithoutSpacesUsesDot()
    {
        await Assert.That(BiFieldNames.ForInstance("Объем")).IsEqualTo("Pars.Объем");
        await Assert.That(BiFieldNames.ForInstance("KS_Описание")).IsEqualTo("Pars.KS_Описание");
    }

    [Test]
    public async Task InstanceNameWithSpacesOrBracketsUsesQuotedBrackets()
    {
        await Assert.That(BiFieldNames.ForInstance("KS_Номер корпуса")).IsEqualTo("Pars['KS_Номер корпуса']");
        await Assert.That(BiFieldNames.ForInstance("KS_Подземная часть (0 или 1)"))
            .IsEqualTo("Pars['KS_Подземная часть (0 или 1)']");
    }

    [Test]
    public async Task TypeParameterUsesTypePrefix()
    {
        await Assert.That(BiFieldNames.ForType("Толщина")).IsEqualTo("Pars.Тип.Pars.Толщина");
        await Assert.That(BiFieldNames.ForType("Описание по классификатору"))
            .IsEqualTo("Pars.Тип.Pars['Описание по классификатору']");
    }

    [Test]
    public async Task NestedObjectParameterKeepsFullTreePathAndBracketNames()
    {
        var profile = BiFieldNames.Append(BiFieldNames.ForType("Профиль"), "Pars");
        await Assert.That(profile).IsEqualTo("Pars.Тип.Pars.Профиль.Pars");
        await Assert.That(BiFieldNames.Append(profile, "KS_Периметр"))
            .IsEqualTo("Pars.Тип.Pars.Профиль.Pars.KS_Периметр");
        await Assert.That(BiFieldNames.Append(profile, "Масса погонного метра"))
            .IsEqualTo("Pars.Тип.Pars.Профиль.Pars['Масса погонного метра']");
    }

    [Test]
    public async Task NumberFormattingIsInvariant()
    {
        await Assert.That(BiFieldNames.FormatNumber(12.5)).IsEqualTo("12.5");
        await Assert.That(BiFieldNames.FormatNumber(-0.000368119)).Contains("-");
        await Assert.That(BiFieldNames.FormatNumber(1234567.25)).DoesNotContain(",");
    }
}

/// <summary>The client speaks the documented upload protocol: start → chunks → complete/abort.</summary>
public sealed class BiExportClientTests
{
    [Test]
    public async Task NormalizesServerAddressWithOrWithoutApiSuffix()
    {
        await Assert.That(BiExportDefaults.StorageServerUrl).IsEqualTo("http://127.0.0.1:8788");
        await Assert.That(BiExportClient.TryNormalizeServerUrl("http://127.0.0.1:8790", out var root, out _)).IsTrue();
        await Assert.That(root!.AbsoluteUri).IsEqualTo("http://127.0.0.1:8790/");

        await Assert.That(BiExportClient.TryNormalizeServerUrl("http://localhost:8790/api/", out var api, out _)).IsTrue();
        await Assert.That(api!.AbsoluteUri).IsEqualTo("http://localhost:8790/");

        await Assert.That(BiExportClient.TryNormalizeServerUrl("ftp://localhost:8790", out _, out var error)).IsFalse();
        await Assert.That(error).IsNotEmpty();
        await Assert.That(BiExportClient.TryNormalizeServerUrl("", out _, out _)).IsFalse();
    }

    [Test]
    public async Task UploadFlowSerializesManifestChunksCompleteAndToken()
    {
        var handler = new RecordingHandler();
        using var http = new HttpClient(handler);
        var client = new BiExportClient(http, new Uri("http://127.0.0.1:8790/"), "secret-upload-token");

        var start = new BiExportStartRequest
        {
            Model = new BiModelManifest { Name = "Демо-проект", ExternalId = "project:demo", FileName = "Demo.rvt" },
            Document = new BiDocumentManifest { Title = "Demo.rvt", RevitVersion = "2024" },
            Client = new BiClientManifest { Version = "1.2.3" }
        };
        var session = await client.StartExportAsync(start, CancellationToken.None);
        await Assert.That(session.ExportId).IsEqualTo("bcv-test");
        await Assert.That(session.ModelId).IsEqualTo("bc-test");
        await Assert.That(handler.Requests[0].Method).IsEqualTo(HttpMethod.Post);
        await Assert.That(handler.Requests[0].Uri.AbsolutePath).IsEqualTo("/api/exports");
        await Assert.That(handler.Requests[0].Authorization).IsEqualTo("Bearer secret-upload-token");
        using (var manifest = JsonDocument.Parse(handler.Requests[0].Body))
        {
            await Assert.That(manifest.RootElement.GetProperty("model").GetProperty("externalId").GetString())
                .IsEqualTo("project:demo");
            await Assert.That(manifest.RootElement.GetProperty("client").GetProperty("version").GetString())
                .IsEqualTo("1.2.3");
        }

        var rows = new List<Dictionary<string, object?>>
        {
            new()
            {
                ["Guid"] = "11111111-1111-4111-8111-111111111101",
                ["ElNum"] = 1,
                ["IsRef"] = 0,
                ["Pars.Объем"] = "12.5",
                ["Pars['KS_Номер корпуса']"] = "Корпус A"
            }
        };
        var chunk = await client.UploadChunkAsync("bcv-test", 0, rows, CancellationToken.None);
        await Assert.That(chunk.TotalRows).IsEqualTo(1);
        await Assert.That(handler.Requests[1].Method).IsEqualTo(HttpMethod.Put);
        await Assert.That(handler.Requests[1].Uri.AbsolutePath)
            .IsEqualTo("/api/exports/bcv-test/chunks/0");
        using (var payload = JsonDocument.Parse(handler.Requests[1].Body))
        {
            var row = payload.RootElement.GetProperty("rows")[0];
            await Assert.That(row.GetProperty("Guid").GetString()).IsEqualTo("11111111-1111-4111-8111-111111111101");
            await Assert.That(row.GetProperty("ElNum").GetInt32()).IsEqualTo(1);
            await Assert.That(row.GetProperty("Pars.Объем").GetString()).IsEqualTo("12.5");
            await Assert.That(row.GetProperty("Pars['KS_Номер корпуса']").GetString()).IsEqualTo("Корпус A");
        }

        var completed = await client.CompleteExportAsync(
            "bcv-test",
            new BiExportCompleteRequest { ElementCount = 1, Chunks = 1, GeometryExpected = 0 },
            CancellationToken.None);
        await Assert.That(completed.State).IsEqualTo("completed");
        await Assert.That(completed.VersionIndex).IsEqualTo(1);
        await Assert.That(handler.Requests[2].Uri.AbsolutePath).IsEqualTo("/api/exports/bcv-test/complete");
        using (var complete = JsonDocument.Parse(handler.Requests[2].Body))
        {
            await Assert.That(complete.RootElement.GetProperty("geometryExpected").GetInt32()).IsEqualTo(0);
            await Assert.That(complete.RootElement.GetProperty("elementCount").GetInt32()).IsEqualTo(1);
            await Assert.That(complete.RootElement.GetProperty("chunks").GetInt32()).IsEqualTo(1);
            await Assert.That(complete.RootElement.TryGetProperty("metadata", out _)).IsFalse();
        }

        var geometry = await client.UploadGeometryAsync(
            "bcv-test",
            new List<BiGeometryItem>
            {
                new()
                {
                    Guid = "11111111-1111-4111-8111-111111111101",
                    Positions = new[] { 0d, 0d, 0d, 1d, 0d, 0d, 0d, 1d, 0d },
                },
                new()
                {
                    Guid = "11111111-1111-4111-8111-111111111102",
                    Bounds = new BiGeometryBounds { Min = new[] { 0d, 0d, 0d }, Max = new[] { 0.4d, 0.4d, 3d } },
                }
            },
            CancellationToken.None);
        await Assert.That(geometry.GeometryElements).IsEqualTo(2);
        await Assert.That(handler.Requests[3].Method).IsEqualTo(HttpMethod.Put);
        await Assert.That(handler.Requests[3].Uri.AbsolutePath).IsEqualTo("/api/exports/bcv-test/geometry");
        using (var geometryPayload = JsonDocument.Parse(handler.Requests[3].Body))
        {
            var items = geometryPayload.RootElement.GetProperty("items");
            await Assert.That(items.GetArrayLength()).IsEqualTo(2);
            await Assert.That(items[0].GetProperty("guid").GetString()).IsEqualTo("11111111-1111-4111-8111-111111111101");
            await Assert.That(items[0].GetProperty("positions").GetArrayLength()).IsEqualTo(9);
            await Assert.That(items[1].GetProperty("bounds").GetProperty("max")[2].GetDouble()).IsEqualTo(3d);
        }

        var aborted = await client.AbortExportAsync("bcv-test", CancellationToken.None);
        await Assert.That(aborted.State).IsEqualTo("aborted");
        await Assert.That(handler.Requests[4].Method).IsEqualTo(HttpMethod.Delete);
        await Assert.That(handler.Requests[4].Body).IsEqualTo(string.Empty);
    }

    [Test]
    public async Task ServerErrorBecomesApiExceptionWithCodeAndMessage()
    {
        var handler = new RecordingHandler
        {
            ErrorStatus = HttpStatusCode.Conflict,
            ErrorBody = """{"error":{"code":"upload_incomplete","message":"Порции загружены не подряд"}}"""
        };
        using var http = new HttpClient(handler);
        var client = new BiExportClient(http, new Uri("http://127.0.0.1:8790/"));

        BiExportApiException? caught = null;
        try
        {
            await client.CompleteExportAsync("bcv-test", new BiExportCompleteRequest(), CancellationToken.None);
        }
        catch (BiExportApiException exception)
        {
            caught = exception;
        }

        await Assert.That(caught).IsNotNull();
        await Assert.That(caught!.Code).IsEqualTo("upload_incomplete");
        await Assert.That(caught.StatusCode).IsEqualTo(HttpStatusCode.Conflict);
        await Assert.That(caught.Message).Contains("Порции загружены не подряд");
        await Assert.That(handler.Requests[0].Authorization).IsNull();
    }

    private sealed class RecordingHandler : HttpMessageHandler
    {
        public List<RecordedRequest> Requests { get; } = new();

        public HttpStatusCode? ErrorStatus { get; init; }

        public string? ErrorBody { get; init; }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            var body = request.Content is null
                ? string.Empty
                : await request.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
            Requests.Add(new RecordedRequest(
                request.Method,
                request.RequestUri!,
                body,
                request.Headers.Authorization?.ToString()));

            if (ErrorStatus is { } errorStatus)
            {
                return new HttpResponseMessage(errorStatus)
                {
                    Content = new StringContent(ErrorBody ?? string.Empty, Encoding.UTF8, "application/json")
                };
            }

            var json = request.Method == HttpMethod.Delete
                ? """{"exportId":"bcv-test","state":"aborted"}"""
                : request.RequestUri!.AbsolutePath.EndsWith("/geometry", StringComparison.Ordinal)
                    ? """{"exportId":"bcv-test","versionId":"bcv-test","received":2,"geometryElements":2,"state":"uploading"}"""
                : request.RequestUri!.AbsolutePath.EndsWith("/chunks/0", StringComparison.Ordinal)
                    ? """{"exportId":"bcv-test","versionId":"bcv-test","index":0,"rows":1,"totalRows":1,"chunks":1,"state":"uploading"}"""
                    : request.RequestUri.AbsolutePath.EndsWith("/complete", StringComparison.Ordinal)
                        ? """{"exportId":"bcv-test","versionId":"bcv-test","state":"completed","modelId":"bc-test","modelName":"Демо-проект","versionIndex":1,"chunks":1,"rows":1,"elements":1,"fields":5}"""
                        : """{"exportId":"bcv-test","versionId":"bcv-test","state":"uploading","modelId":"bc-test","modelName":"Демо-проект"}""";
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };
        }
    }

    private sealed record RecordedRequest(
        HttpMethod Method,
        Uri Uri,
        string Body,
        string? Authorization);
}
