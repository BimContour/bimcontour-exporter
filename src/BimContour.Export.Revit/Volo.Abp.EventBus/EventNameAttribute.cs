using System;
using System.Linq;

namespace Volo.Abp.EventBus;

[AttributeUsage(AttributeTargets.Class)]
internal class EventNameAttribute : Attribute, IEventNameProvider
{
	public virtual string Name { get; }

	public EventNameAttribute(string name)
	{
		Name = Check.NotNullOrWhiteSpace(name, "name");
	}

	public static string GetNameOrDefault<TEvent>()
	{
		return GetNameOrDefault(typeof(TEvent));
	}

	public static string GetNameOrDefault(Type eventType)
	{
		Check.NotNull(eventType, "eventType");
		return eventType.GetCustomAttributes(inherit: true).OfType<IEventNameProvider>().FirstOrDefault()?.GetName(eventType) ?? eventType.FullName;
	}

	public string GetName(Type eventType)
	{
		return Name;
	}
}
