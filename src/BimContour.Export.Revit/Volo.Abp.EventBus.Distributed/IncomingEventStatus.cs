namespace Volo.Abp.EventBus.Distributed;

internal enum IncomingEventStatus
{
	Pending,
	Discarded,
	Processed
}
