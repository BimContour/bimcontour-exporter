using System;
using Volo.Abp.Data;

namespace Volo.Abp.EventBus.Distributed;

internal interface IOutgoingEventInfo : IHasExtraProperties
{
	Guid Id { get; }

	string EventName { get; }

	byte[] EventData { get; }

	DateTime CreationTime { get; }
}
