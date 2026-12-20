using System;

namespace Volo.Abp.EventBus;

[AttributeUsage(AttributeTargets.Class)]
internal class GenericEventNameAttribute : Attribute, IEventNameProvider
{
	public string? Prefix { get; set; }

	public string? Postfix { get; set; }

	public virtual string GetName(Type eventType)
	{
		if (!eventType.IsGenericType)
		{
			throw new AbpException("Given type is not generic: " + eventType.AssemblyQualifiedName);
		}
		Type[] genericArguments = eventType.GetGenericArguments();
		if (genericArguments.Length > 1)
		{
			throw new AbpException("Given type has more than one generic argument: " + eventType.AssemblyQualifiedName);
		}
		string text = EventNameAttribute.GetNameOrDefault(genericArguments[0]);
		if (!Prefix.IsNullOrEmpty())
		{
			text = Prefix + text;
		}
		if (!Postfix.IsNullOrEmpty())
		{
			text += Postfix;
		}
		return text;
	}
}
