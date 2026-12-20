using System;
using System.IO;
using System.Reflection;
using System.Text.Json;
using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Internal.Telemetry.Activity.Contracts;
using Volo.Abp.Internal.Telemetry.Constants.Enums;
using Volo.Abp.Internal.Telemetry.Helpers;

namespace Volo.Abp.Internal.Telemetry.Activity.Providers;

[ExposeServices(new Type[]
{
	typeof(ITelemetryActivityEventEnricher),
	typeof(IHasParentTelemetryActivityEventEnricher<TelemetrySessionInfoEnricher>)
})]
internal sealed class TelemetryApplicationInfoEnricher : TelemetryActivityEventEnricher, IHasParentTelemetryActivityEventEnricher<TelemetrySessionInfoEnricher>
{
	private readonly ITelemetryActivityStorage _telemetryActivityStorage;

	public TelemetryApplicationInfoEnricher(ITelemetryActivityStorage telemetryActivityStorage, IServiceProvider serviceProvider)
		: base(serviceProvider)
	{
		_telemetryActivityStorage = telemetryActivityStorage;
	}

	protected override Task<bool> CanExecuteAsync(ActivityContext context)
	{
		return Task.FromResult(context.SessionType == SessionType.ApplicationRuntime);
	}

	protected override Task ExecuteAsync(ActivityContext context)
	{
		try
		{
			Assembly entryAssembly = Assembly.GetEntryAssembly();
			if ((object)entryAssembly == null)
			{
				context.Terminate();
				return Task.CompletedTask;
			}
			AbpProjectMetaData abpProjectMetaData = AbpProjectMetadataReader.ReadProjectMetadata(entryAssembly);
			if (abpProjectMetaData == null || !abpProjectMetaData.ProjectId.HasValue || abpProjectMetaData.AbpSlnPath.IsNullOrEmpty())
			{
				context.Terminate();
				return Task.CompletedTask;
			}
			Guid? guid = ReadSolutionIdFromSolutionPath(abpProjectMetaData.AbpSlnPath);
			if (!guid.HasValue)
			{
				IgnoreChildren = true;
				context.Terminate();
				return Task.CompletedTask;
			}
			context.Current["SolutionId"] = guid;
			if (!_telemetryActivityStorage.ShouldAddProjectInfo(abpProjectMetaData.ProjectId.Value))
			{
				IgnoreChildren = true;
				return Task.CompletedTask;
			}
			context.ExtraProperties["SolutionPath"] = abpProjectMetaData.AbpSlnPath;
			context.Current["ProjectType"] = abpProjectMetaData.Role ?? string.Empty;
			context.Current["ProjectId"] = abpProjectMetaData.ProjectId.Value;
			context.Current["HasProjectInfo"] = true;
		}
		catch
		{
		}
		return Task.CompletedTask;
	}

	private static Guid? ReadSolutionIdFromSolutionPath(string solutionPath)
	{
		try
		{
			if (solutionPath.IsNullOrEmpty())
			{
				return null;
			}
			using FileStream utf8Json = new FileStream(solutionPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
			using JsonDocument jsonDocument = JsonDocument.Parse(utf8Json, new JsonDocumentOptions
			{
				AllowTrailingCommas = true
			});
			if (jsonDocument.RootElement.TryGetProperty("id", out var value) && value.TryGetGuid(out var value2))
			{
				return value2;
			}
		}
		catch
		{
		}
		return null;
	}
}
