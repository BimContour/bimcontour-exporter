using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Internal.Telemetry.Activity;
using Volo.Abp.Internal.Telemetry.Activity.Contracts;
using Volo.Abp.Internal.Telemetry.Constants;

namespace Volo.Abp.Internal.Telemetry;

internal class TelemetryActivitySender : ITelemetryActivitySender, IScopedDependency
{
	private readonly ITelemetryActivityStorage _telemetryActivityStorage;

	private readonly ILogger<TelemetryActivitySender> _logger;

	private const int ActivitySendBatchSize = 50;

	private const int MaxRetryAttempts = 3;

	private const int RetryDelayMilliseconds = 1000;

	public TelemetryActivitySender(ITelemetryActivityStorage telemetryActivityStorage, ILogger<TelemetryActivitySender> logger)
	{
		_telemetryActivityStorage = telemetryActivityStorage;
		_logger = logger;
	}

	public async Task TrySendQueuedActivitiesAsync()
	{
		if (_telemetryActivityStorage.ShouldSendActivities())
		{
			await SendActivitiesAsync().ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	private async Task SendActivitiesAsync()
	{
		try
		{
			IEnumerable<ActivityEvent[]> enumerable = CreateActivityBatches(_telemetryActivityStorage.GetActivities());
			using HttpClient httpClient = new HttpClient();
			ConfigureHttpClientAuthentication(httpClient);
			foreach (ActivityEvent[] item in enumerable)
			{
				if (!(await TrySendBatchWithRetriesAsync(httpClient, item).ConfigureAwait(continueOnCapturedContext: false)))
				{
					break;
				}
			}
		}
		catch
		{
		}
	}

	private async Task<bool> TrySendBatchWithRetriesAsync(HttpClient httpClient, ActivityEvent[] activities)
	{
		int currentAttempt = 0;
		while (currentAttempt < 3)
		{
			try
			{
				HttpResponseMessage httpResponseMessage = await httpClient.PostAsync(AbpPlatformUrls.AbpTelemetryApiUrl + "api/telemetry/collect", new StringContent(JsonSerializer.Serialize(activities), Encoding.UTF8, "application/json")).ConfigureAwait(continueOnCapturedContext: false);
				if (httpResponseMessage.IsSuccessStatusCode)
				{
					_telemetryActivityStorage.DeleteActivities(activities);
				}
				else
				{
					_logger.LogWithLevel(LogLevel.Trace, $"Failed to send telemetry activities. Status code: {httpResponseMessage.StatusCode}, Reason: {httpResponseMessage.ReasonPhrase}");
					_telemetryActivityStorage.MarkActivitiesAsFailed(activities);
				}
				return true;
			}
			catch (Exception ex)
			{
				_logger.LogWithLevel(LogLevel.Trace, "Error sending telemetry activities: " + ex.Message);
				currentAttempt++;
				await Task.Delay(currentAttempt * 1000).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
		_logger.LogWithLevel(LogLevel.Trace, "Max retries reached. Failed to send telemetry activities.");
		return false;
	}

	private static IEnumerable<ActivityEvent[]> CreateActivityBatches(List<ActivityEvent> activities)
	{
		return from x in activities.Select((ActivityEvent x, int i) => new
			{
				Index = i,
				Value = x
			})
			group x by x.Index / 50 into x
			select x.Select(v => v.Value).ToArray();
	}

	private static void ConfigureHttpClientAuthentication(HttpClient httpClient)
	{
		if (File.Exists(TelemetryPaths.AccessToken))
		{
			string text = File.ReadAllText(TelemetryPaths.AccessToken, Encoding.UTF8);
			if (!text.IsNullOrEmpty())
			{
				httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", text);
			}
		}
	}
}
