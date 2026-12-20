using System;
using System.Diagnostics;

namespace Microsoft.Win32.TaskScheduler.Fluent;

internal class SettingsBuilder : BaseBuilder
{
	internal SettingsBuilder(BuilderInfo taskBuilder)
		: base(taskBuilder)
	{
	}

	public SettingsBuilder AllowingStartIfOnBatteries()
	{
		TaskDef.Settings.DisallowStartIfOnBatteries = false;
		return this;
	}

	public SettingsBuilder AllowingStartOnRemoteAppSession()
	{
		TaskDef.Settings.DisallowStartOnRemoteAppSession = false;
		return this;
	}

	public SettingsBuilder DataIs(string data)
	{
		TaskDef.Data = data;
		return this;
	}

	public SettingsBuilder DeletingTaskAfter(TimeSpan duration)
	{
		TaskDef.Settings.DeleteExpiredTaskAfter = duration;
		return this;
	}

	public SettingsBuilder DisallowingDemandStart()
	{
		TaskDef.Settings.AllowDemandStart = false;
		return this;
	}

	public SettingsBuilder DisallowingHardTerminate()
	{
		TaskDef.Settings.AllowHardTerminate = false;
		return this;
	}

	public SettingsBuilder ExecutingAtMost(TimeSpan duration)
	{
		TaskDef.Settings.ExecutionTimeLimit = duration;
		return this;
	}

	public SettingsBuilder InstancesAre(TaskInstancesPolicy policy)
	{
		TaskDef.Settings.MultipleInstances = policy;
		return this;
	}

	public SettingsBuilder NotStoppingIfGoingOnBatteries()
	{
		TaskDef.Settings.StopIfGoingOnBatteries = true;
		return this;
	}

	public SettingsBuilder OnlyIfIdle()
	{
		TaskDef.Settings.RunOnlyIfIdle = true;
		return this;
	}

	public SettingsBuilder OnlyIfNetworkAvailable()
	{
		TaskDef.Settings.RunOnlyIfNetworkAvailable = true;
		return this;
	}

	public SettingsBuilder PriorityIs(ProcessPriorityClass priority)
	{
		TaskDef.Settings.Priority = priority;
		return this;
	}

	public SettingsBuilder RestartingEvery(TimeSpan interval)
	{
		TaskDef.Settings.RestartInterval = interval;
		return this;
	}

	public SettingsBuilder StartingWhenAvailable()
	{
		TaskDef.Settings.StartWhenAvailable = true;
		return this;
	}

	public SettingsBuilder WakingToRun()
	{
		TaskDef.Settings.WakeToRun = true;
		return this;
	}
}
