using System;

namespace Volo.Abp.EventBus.Local;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
internal class LocalEventHandlerOrderAttribute : Attribute
{
	public int Order { get; set; }

	public LocalEventHandlerOrderAttribute(int order)
	{
		Order = order;
	}
}
