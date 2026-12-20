using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using Volo.Abp.Internal.Telemetry.Constants;
using Volo.Abp.Internal.Telemetry.Constants.Enums;
using Volo.Abp.Internal.Telemetry.EnvironmentInspection.Contracts;
using Volo.Abp.Internal.Telemetry.EnvironmentInspection.Core;

namespace Volo.Abp.Internal.Telemetry.EnvironmentInspection.Detectors;

internal sealed class AbpStudioDetector : SoftwareDetector
{
	private const string AbpStudioVersionExtensionName = "Volo.Abp.Studio.Extensions.StandardSolutionTemplates";

	public override string Name => "Abp Studio";

	public override Task<SoftwareInfo?> DetectAsync()
	{
		try
		{
			string abpStudioUiTheme = GetAbpStudioUiTheme();
			string abpStudioVersion = GetAbpStudioVersion();
			return Task.FromResult(new SoftwareInfo(Name, abpStudioVersion, abpStudioUiTheme, SoftwareType.AbpStudio));
		}
		catch
		{
			return Task.FromResult<SoftwareInfo>(null);
		}
	}

	private string? GetAbpStudioUiTheme()
	{
		string path = Path.Combine(TelemetryPaths.Studio, "ui", "ide-state.json");
		if (!File.Exists(path))
		{
			return null;
		}
		using FileStream utf8Json = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
		using JsonDocument jsonDocument = JsonDocument.Parse(utf8Json, new JsonDocumentOptions
		{
			AllowTrailingCommas = true
		});
		JsonElement value;
		return jsonDocument.RootElement.TryGetProperty("theme", out value) ? value.GetString() : null;
	}

	private string? GetAbpStudioVersion()
	{
		string path = Path.Combine(TelemetryPaths.Studio, "extensions.json");
		if (!File.Exists(path))
		{
			return null;
		}
		using FileStream utf8Json = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
		using JsonDocument jsonDocument = JsonDocument.Parse(utf8Json, new JsonDocumentOptions
		{
			AllowTrailingCommas = true
		});
		if (jsonDocument.RootElement.TryGetProperty("Extensions", out var value) && value.ValueKind == JsonValueKind.Array)
		{
			foreach (JsonElement item in value.EnumerateArray())
			{
				if (item.TryGetProperty("name", out var value2) && value2.GetString() == "Volo.Abp.Studio.Extensions.StandardSolutionTemplates" && item.TryGetProperty("version", out var value3))
				{
					return value3.GetString();
				}
			}
		}
		return null;
	}
}
