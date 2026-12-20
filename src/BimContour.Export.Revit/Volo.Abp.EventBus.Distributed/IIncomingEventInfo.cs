using System;
using Volo.Abp.Data;

namespace Volo.Abp.EventBus.Distributed;

internal interface IIncomingEventInfo : IHasExtraProperties
{
	Guid Id { get; }

	string MessageId { get; }

	string EventName { get; }

	byte[] EventData { get; }

	DateTime CreationTime { get; }
}
