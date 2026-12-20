using System;
using System.Collections.Generic;
using Volo.Abp.Internal.Telemetry.Constants.Enums;

namespace Volo.Abp.Internal.Telemetry.Activity;

internal class ActivityContext
{
	public ActivityEvent Current { get; }

	public Dictionary<string, object> ExtraProperties { get; } = new Dictionary<string, object>();

	public bool IsTerminated { get; private set; }

	public Guid? ProjectId => Current.Get<Guid?>("ProjectId");

	public Guid? SolutionId => Current.Get<Guid?>("SolutionId");

	public SessionType? SessionType => Current.Get<SessionType?>("SessionType");

	public string? DeviceId => Current.Get<string>("DeviceId");

	public string? SolutionPath
	{
		get
		{
			if (!ExtraProperties.TryGetValue("SolutionPath", out object value))
			{
				return null;
			}
			return value?.ToString();
		}
	}

	private ActivityContext(ActivityEvent current)
	{
		Current = current;
	}

	public static ActivityContext Create(string activityName, string? details = null, Action<Dictionary<string, object>>? additionalProperties = null)
	{
		ActivityEvent activityEvent = new ActivityEvent(activityName, details);
		if (additionalProperties != null)
		{
			Dictionary<string, object> obj = (Dictionary<string, object>)(activityEvent["AdditionalProperties"] = new Dictionary<string, object>());
			additionalProperties(obj);
		}
		return new ActivityContext(activityEvent);
	}

	public void Terminate()
	{
		IsTerminated = true;
	}
}
