using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Internal.Telemetry.Activity.Contracts;
using Volo.Abp.Internal.Telemetry.Constants;
using Volo.Abp.Internal.Telemetry.Helpers;

namespace Volo.Abp.Internal.Telemetry.Activity.Storage;

internal class TelemetryActivityStorage : ITelemetryActivityStorage, ISingletonDependency
{
	private static readonly JsonSerializerOptions JsonSerializerOptions = new JsonSerializerOptions
	{
		PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
		Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
	};

	private TelemetryActivityStorageState State { get; }

	public TelemetryActivityStorage()
	{
		CreateDirectoryIfNotExist();
		DeleteExistingOldInformation();
		State = LoadState();
	}

	public void SaveActivity(ActivityEvent activityEvent)
	{
		State.Activities.Add(activityEvent);
		string text = activityEvent.Get<string>("ActivityName");
		if (text == "AbpStudio.Close" || text == "AbpStudio.Close.WithoutLogin")
		{
			State.SessionId = null;
		}
		if (activityEvent.HasDeviceInfo())
		{
			State.LastDeviceInfoAddTime = DateTimeOffset.UtcNow;
		}
		if (activityEvent.HasSolutionInfo())
		{
			Guid? guid = activityEvent.Get<Guid?>("SolutionId");
			if (guid.HasValue && guid.Value != Guid.Empty)
			{
				State.Solutions[guid.Value] = DateTimeOffset.UtcNow;
			}
		}
		if (activityEvent.HasProjectInfo())
		{
			Guid? guid2 = activityEvent.Get<Guid?>("ProjectId");
			if (guid2.HasValue && guid2.Value != Guid.Empty)
			{
				State.Projects[guid2.Value] = DateTimeOffset.UtcNow;
			}
		}
		SaveState();
	}

	public List<ActivityEvent> GetActivities()
	{
		return new List<ActivityEvent>(State.Activities);
	}

	public Guid InitializeOrGetSession()
	{
		if (State.SessionId.HasValue)
		{
			return State.SessionId.Value;
		}
		State.SessionId = Guid.NewGuid();
		SaveState();
		return State.SessionId.Value;
	}

	public void DeleteActivities(ActivityEvent[] activities)
	{
		HashSet<Guid> activityIds = new HashSet<Guid>(activities.Select((ActivityEvent x) => x.Get<Guid>("Id")));
		State.Activities.RemoveAll((ActivityEvent x) => activityIds.Contains(x.Get<Guid>("Id")));
		SaveState();
	}

	public void MarkActivitiesAsFailed(ActivityEvent[] activities)
	{
		DateTimeOffset utcNow = DateTimeOffset.UtcNow;
		foreach (ActivityEvent activityEvent in activities)
		{
			Guid activityId = activityEvent.Get<Guid>("Id");
			if (State.FailedActivities.TryGetValue(activityId, out FailedActivityInfo value))
			{
				value.RetryCount++;
				value.LastFailTime = utcNow;
				if (value.IsExpired())
				{
					State.Activities.RemoveAll((ActivityEvent x) => x.Get<Guid>("Id") == activityId);
					State.FailedActivities.Remove(activityId);
				}
			}
			else
			{
				State.FailedActivities[activityId] = new FailedActivityInfo
				{
					FirstFailTime = utcNow,
					LastFailTime = utcNow,
					RetryCount = 1
				};
			}
		}
		SaveState();
	}

	public bool ShouldAddDeviceInfo()
	{
		if (State.LastDeviceInfoAddTime.HasValue)
		{
			DateTimeOffset utcNow = DateTimeOffset.UtcNow;
			DateTimeOffset? lastDeviceInfoAddTime = State.LastDeviceInfoAddTime;
			return utcNow - lastDeviceInfoAddTime > TelemetryPeriod.InformationSendPeriod;
		}
		return true;
	}

	public bool ShouldAddSolutionInformation(Guid solutionId)
	{
		if (State.Solutions.TryGetValue(solutionId, out var value))
		{
			return DateTimeOffset.UtcNow - value > TelemetryPeriod.InformationSendPeriod;
		}
		return true;
	}

	public bool ShouldAddProjectInfo(Guid projectId)
	{
		if (State.Projects.TryGetValue(projectId, out var value))
		{
			return DateTimeOffset.UtcNow - value > TelemetryPeriod.InformationSendPeriod;
		}
		return true;
	}

	public bool ShouldSendActivities()
	{
		if (State.ActivitySendTime.HasValue)
		{
			DateTimeOffset utcNow = DateTimeOffset.UtcNow;
			DateTimeOffset? activitySendTime = State.ActivitySendTime;
			return utcNow - activitySendTime > TelemetryPeriod.ActivitySendPeriod;
		}
		return true;
	}

	private void SaveState()
	{
		try
		{
			string contents = Cryptography.Encrypt(JsonSerializer.Serialize(State, JsonSerializerOptions));
			File.WriteAllText(TelemetryPaths.ActivityStorage, contents, Encoding.UTF8);
		}
		catch
		{
		}
	}

	private static void DeleteExistingOldInformation()
	{
		try
		{
			FileInfo fileInfo = new FileInfo(TelemetryPaths.ActivityStorage);
			if (fileInfo.Exists && fileInfo.CreationTime < new DateTime(2025, 12, 1))
			{
				fileInfo.Delete();
			}
		}
		catch
		{
		}
	}

	private static TelemetryActivityStorageState LoadState()
	{
		try
		{
			if (!File.Exists(TelemetryPaths.ActivityStorage))
			{
				return new TelemetryActivityStorageState();
			}
			string text = MutexExecutor.ReadFileSafely(TelemetryPaths.ActivityStorage);
			if (text.IsNullOrEmpty())
			{
				return new TelemetryActivityStorageState();
			}
			TelemetryActivityStorageState? telemetryActivityStorageState = JsonSerializer.Deserialize<TelemetryActivityStorageState>(Cryptography.Decrypt(text), JsonSerializerOptions);
			telemetryActivityStorageState.Activities = telemetryActivityStorageState.Activities.Where((ActivityEvent x) => x != null).ToList();
			return telemetryActivityStorageState;
		}
		catch
		{
			return new TelemetryActivityStorageState();
		}
	}

	private static void CreateDirectoryIfNotExist()
	{
		try
		{
			string directoryName = Path.GetDirectoryName(TelemetryPaths.ActivityStorage);
			if (!Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
		}
		catch
		{
		}
	}
}
