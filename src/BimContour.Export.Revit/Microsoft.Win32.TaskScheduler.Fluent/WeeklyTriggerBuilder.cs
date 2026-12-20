namespace Microsoft.Win32.TaskScheduler.Fluent;

internal class WeeklyTriggerBuilder : TriggerBuilder
{
	internal WeeklyTriggerBuilder(BuilderInfo taskBuilder, short interval)
		: base(taskBuilder)
	{
		TriggerCollection triggers = TaskDef.Triggers;
		WeeklyTrigger weeklyTrigger = new WeeklyTrigger(DaysOfTheWeek.Sunday, 1)
		{
			WeeksInterval = interval
		};
		Trigger unboundTrigger = weeklyTrigger;
		trigger = weeklyTrigger;
		triggers.Add(unboundTrigger);
	}

	public TriggerBuilder On(DaysOfTheWeek dow)
	{
		((WeeklyTrigger)trigger).DaysOfWeek = dow;
		return this;
	}
}
