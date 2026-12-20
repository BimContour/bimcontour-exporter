using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Internal.Telemetry.Activity.Contracts;

namespace Volo.Abp.Internal.Telemetry.Activity.Providers;

[ExposeServices(new Type[]
{
	typeof(ITelemetryActivityEventEnricher),
	typeof(IHasParentTelemetryActivityEventEnricher<TelemetrySessionInfoEnricher>)
})]
internal sealed class TelemetrySolutionInfoEnricher : TelemetryActivityEventEnricher, IHasParentTelemetryActivityEventEnricher<TelemetrySessionInfoEnricher>
{
	private readonly ITelemetryActivityStorage _telemetryActivityStorage;

	public TelemetrySolutionInfoEnricher(ITelemetryActivityStorage telemetryActivityStorage, IServiceProvider serviceProvider)
		: base(serviceProvider)
	{
		_telemetryActivityStorage = telemetryActivityStorage;
	}

	protected override Task<bool> CanExecuteAsync(ActivityContext context)
	{
		if (context.SolutionId.HasValue && !context.SolutionPath.IsNullOrEmpty())
		{
			return Task.FromResult(_telemetryActivityStorage.ShouldAddSolutionInformation(context.SolutionId.Value));
		}
		return Task.FromResult(result: false);
	}

	protected override Task ExecuteAsync(ActivityContext context)
	{
		try
		{
			if (context.SolutionPath.IsNullOrEmpty())
			{
				return Task.CompletedTask;
			}
			using JsonDocument jsonDocument = JsonDocument.Parse(File.ReadAllText(context.SolutionPath), new JsonDocumentOptions
			{
				AllowTrailingCommas = true
			});
			JsonElement rootElement = jsonDocument.RootElement;
			if (rootElement.TryGetProperty("versions", out var value))
			{
				AddVersions(context, value);
			}
			if (rootElement.TryGetProperty("creatingStudioConfiguration", out var value2))
			{
				AddSolutionCreationConfiguration(context, value2);
			}
			if (rootElement.TryGetProperty("modules", out var value3))
			{
				AddModuleInfo(context, value3);
			}
			context.Current["HasSolutionInfo"] = true;
		}
		catch
		{
		}
		return Task.CompletedTask;
	}

	private static void AddVersions(ActivityContext context, JsonElement config)
	{
		context.Current["FirstAbpVersion"] = TelemetryJsonExtensions.GetStringOrNull(config, "AbpFramework");
		context.Current["FirstDotnetVersion"] = TelemetryJsonExtensions.GetStringOrNull(config, "TargetDotnetFramework");
	}

	private static void AddSolutionCreationConfiguration(ActivityContext context, JsonElement config)
	{
		context.Current["Template"] = TelemetryJsonExtensions.GetStringOrNull(config, "template");
		context.Current["CreatedAbpStudioVersion"] = TelemetryJsonExtensions.GetStringOrNull(config, "createdAbpStudioVersion");
		context.Current["MultiTenancy"] = TelemetryJsonExtensions.GetBooleanOrNull(config, "multiTenancy");
		context.Current["UiFramework"] = TelemetryJsonExtensions.GetStringOrNull(config, "uiFramework");
		context.Current["DatabaseProvider"] = TelemetryJsonExtensions.GetStringOrNull(config, "databaseProvider");
		context.Current["Theme"] = TelemetryJsonExtensions.GetStringOrNull(config, "theme");
		context.Current["ThemeStyle"] = TelemetryJsonExtensions.GetStringOrNull(config, "themeStyle");
		context.Current["HasPublicWebsite"] = TelemetryJsonExtensions.GetBooleanOrNull(config, "publicWebsite");
		context.Current["IsTiered"] = TelemetryJsonExtensions.GetBooleanOrNull(config, "tiered");
		context.Current["SocialLogins"] = TelemetryJsonExtensions.GetBooleanOrNull(config, "socialLogin");
		context.Current["DatabaseManagementSystem"] = TelemetryJsonExtensions.GetStringOrNull(config, "databaseManagementSystem");
		context.Current["IsSeparateTenantSchema"] = TelemetryJsonExtensions.GetBooleanOrNull(config, "separateTenantSchema");
		context.Current["MobileFramework"] = TelemetryJsonExtensions.GetStringOrNull(config, "mobileFramework");
		context.Current["IncludeTests"] = TelemetryJsonExtensions.GetBooleanOrNull(config, "includeTests");
		context.Current["DynamicLocalization"] = TelemetryJsonExtensions.GetBooleanOrNull(config, "dynamicLocalization");
		context.Current["KubernetesConfiguration"] = TelemetryJsonExtensions.GetBooleanOrNull(config, "kubernetesConfiguration");
		context.Current["GrafanaDashboard"] = TelemetryJsonExtensions.GetBooleanOrNull(config, "grafanaDashboard");
		context.Current["SampleCrudPage"] = TelemetryJsonExtensions.GetBooleanOrNull(config, "sampleCrudPage");
		context.Current["CreationTool"] = TelemetryJsonExtensions.GetStringOrNull(config, "creationTool");
		context.Current["Aspire"] = TelemetryJsonExtensions.GetBooleanOrNull(config, "aspire");
	}

	private static void AddModuleInfo(ActivityContext context, JsonElement modulesElement)
	{
		List<Dictionary<string, object>> list = new List<Dictionary<string, object>>();
		foreach (JsonProperty item in modulesElement.EnumerateObject())
		{
			string moduleFilePath = GetModuleFilePath(context.SolutionPath, item);
			if (!moduleFilePath.IsNullOrEmpty())
			{
				ExtractModuleImportsInfo(moduleFilePath, list);
			}
		}
		context.Current["InstalledModules"] = list;
	}

	private static void ExtractModuleImportsInfo(string modulePath, List<Dictionary<string, object?>> modules)
	{
		using JsonDocument jsonDocument = JsonDocument.Parse(File.ReadAllText(modulePath), new JsonDocumentOptions
		{
			AllowTrailingCommas = true
		});
		if (!jsonDocument.RootElement.TryGetProperty("imports", out var value))
		{
			return;
		}
		foreach (JsonProperty item in value.EnumerateObject())
		{
			string moduleFilePath = GetModuleFilePath(modulePath, item);
			if (!moduleFilePath.IsNullOrEmpty())
			{
				ExtractModuleImportsInfo(moduleFilePath, modules);
				continue;
			}
			modules.Add(new Dictionary<string, object>
			{
				{ "ModuleName", item.Name },
				{
					"ModuleVersion",
					TelemetryJsonExtensions.GetStringOrNull(item.Value, "version")
				},
				{
					"ModuleInstallationTime",
					TelemetryJsonExtensions.GetDateTimeOffsetOrNull(item.Value, "creationTime")
				}
			});
		}
	}

	private static string? GetModuleFilePath(string solutionPath, JsonProperty module)
	{
		string stringOrNull = TelemetryJsonExtensions.GetStringOrNull(module.Value, "path");
		if (stringOrNull.IsNullOrEmpty())
		{
			return null;
		}
		string text = Path.Combine(Path.GetDirectoryName(solutionPath), stringOrNull);
		if (!File.Exists(text))
		{
			return null;
		}
		return text;
	}
}
