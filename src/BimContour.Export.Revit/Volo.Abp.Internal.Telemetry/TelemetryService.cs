using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Internal.Telemetry.Activity;
using Volo.Abp.Internal.Telemetry.Activity.Contracts;

namespace Volo.Abp.Internal.Telemetry;

internal class TelemetryService : ITelemetryService, IScopedDependency
{
	private readonly IServiceScopeFactory _serviceScopeFactory;

	public TelemetryService(IServiceScopeFactory serviceScopeFactory)
	{
		_serviceScopeFactory = serviceScopeFactory;
	}

	public IAsyncDisposable TrackActivityAsync(string activityName, Action<Dictionary<string, object>>? additionalProperties = null)
	{
		Check.NotNullOrEmpty(activityName, "activityName");
		Stopwatch stopwatch = Stopwatch.StartNew();
		Volo.Abp.Internal.Telemetry.Activity.ActivityContext context = Volo.Abp.Internal.Telemetry.Activity.ActivityContext.Create(activityName, null, additionalProperties);
		return new AsyncDisposeFunc(async () =>
		{
			stopwatch.Stop();
			context.Current["ActivityDuration"] = stopwatch.ElapsedMilliseconds;
			await AddActivityAsync(context).ConfigureAwait(continueOnCapturedContext: false);
		});
	}

	public async Task AddActivityAsync(string activityName, Action<Dictionary<string, object>>? additionalProperties = null)
	{
		Check.NotNullOrEmpty(activityName, "activityName");
		Volo.Abp.Internal.Telemetry.Activity.ActivityContext context = Volo.Abp.Internal.Telemetry.Activity.ActivityContext.Create(activityName, null, additionalProperties);
		await AddActivityAsync(context).ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task AddErrorActivityAsync(Action<Dictionary<string, object>> additionalProperties)
	{
		Volo.Abp.Internal.Telemetry.Activity.ActivityContext context = Volo.Abp.Internal.Telemetry.Activity.ActivityContext.Create("Error", null, additionalProperties);
		await AddActivityAsync(context).ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task AddErrorActivityAsync(string errorMessage)
	{
		Volo.Abp.Internal.Telemetry.Activity.ActivityContext context = Volo.Abp.Internal.Telemetry.Activity.ActivityContext.Create("Error", errorMessage);
		await AddActivityAsync(context).ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task AddErrorForActivityAsync(string failingActivity, string errorMessage)
	{
		Check.NotNullOrEmpty(failingActivity, "failingActivity");
		Volo.Abp.Internal.Telemetry.Activity.ActivityContext context = Volo.Abp.Internal.Telemetry.Activity.ActivityContext.Create("Error", errorMessage, (Dictionary<string, object> configure) =>
		{
			configure["FailingActivity"] = failingActivity;
		});
		await AddActivityAsync(context).ConfigureAwait(continueOnCapturedContext: false);
	}

	private Task AddActivityAsync(Volo.Abp.Internal.Telemetry.Activity.ActivityContext context)
	{
		Task telemetryTask = Task.Run(async () =>
		{
			using IServiceScope scope = _serviceScopeFactory.CreateScope();
			ITelemetryActivityEventBuilder requiredService = scope.ServiceProvider.GetRequiredService<ITelemetryActivityEventBuilder>();
			ITelemetryActivityStorage requiredService2 = scope.ServiceProvider.GetRequiredService<ITelemetryActivityStorage>();
			ITelemetryActivitySender requiredService3 = scope.ServiceProvider.GetRequiredService<ITelemetryActivitySender>();
			await BuildAndSendActivityAsync(context, requiredService, requiredService2, requiredService3).ConfigureAwait(continueOnCapturedContext: false);
		});
		AppDomain.CurrentDomain.ProcessExit += (object _, EventArgs _) =>
		{
			try
			{
				telemetryTask.Wait(TimeSpan.FromSeconds(10.0));
			}
			catch
			{
			}
		};
		Console.CancelKeyPress += (object _, ConsoleCancelEventArgs _) =>
		{
			try
			{
				telemetryTask.Wait(TimeSpan.FromSeconds(10.0));
			}
			catch
			{
			}
		};
		return Task.CompletedTask;
	}

	private static async Task BuildAndSendActivityAsync(Volo.Abp.Internal.Telemetry.Activity.ActivityContext context, ITelemetryActivityEventBuilder telemetryActivityEventBuilder, ITelemetryActivityStorage telemetryActivityStorage, ITelemetryActivitySender telemetryActivitySender)
	{
		_ = 1;
		try
		{
			Volo.Abp.Internal.Telemetry.Activity.ActivityEvent activityEvent = await telemetryActivityEventBuilder.BuildAsync(context).ConfigureAwait(continueOnCapturedContext: false);
			if (activityEvent != null)
			{
				telemetryActivityStorage.SaveActivity(activityEvent);
				await telemetryActivitySender.TrySendQueuedActivitiesAsync().ConfigureAwait(continueOnCapturedContext: false);
			}
		}
		catch
		{
		}
	}
}
