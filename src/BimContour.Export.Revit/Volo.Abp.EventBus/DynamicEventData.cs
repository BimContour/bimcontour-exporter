namespace Volo.Abp.EventBus;

internal class DynamicEventData
{
	public string EventName { get; }

	public object Data { get; }

	public DynamicEventData(string eventName, object data)
	{
		EventName = Check.NotNullOrWhiteSpace(eventName, "eventName");
		Data = Check.NotNull(data, "data");
	}
}
