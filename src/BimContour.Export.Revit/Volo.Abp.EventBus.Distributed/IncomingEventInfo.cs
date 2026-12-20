using System;
using System.Collections.Generic;
using Volo.Abp.Data;

namespace Volo.Abp.EventBus.Distributed;

internal class IncomingEventInfo : IIncomingEventInfo, IHasExtraProperties
{
	public static int MaxEventNameLength { get; set; } = 256;

	public ExtraPropertyDictionary ExtraProperties { get; protected set; }

	public Guid Id { get; }

	public string MessageId { get; }

	public string EventName { get; }

	public byte[] EventData { get; }

	public DateTime CreationTime { get; }

	public IncomingEventStatus Status { get; set; }

	public DateTime? HandledTime { get; set; }

	public int RetryCount { get; set; }

	public DateTime? NextRetryTime { get; set; }

	protected IncomingEventInfo()
	{
		ExtraProperties = new ExtraPropertyDictionary();
		this.SetDefaultsForExtraProperties();
	}

	public IncomingEventInfo(Guid id, string messageId, string eventName, byte[] eventData, DateTime creationTime, IncomingEventStatus status = IncomingEventStatus.Pending, DateTime? handledTime = null, int retryCount = 0, DateTime? nextRetryTime = null)
	{
		Id = id;
		MessageId = messageId;
		EventName = Check.NotNullOrWhiteSpace(eventName, "eventName", MaxEventNameLength);
		EventData = eventData;
		CreationTime = creationTime;
		Status = status;
		HandledTime = handledTime;
		RetryCount = retryCount;
		NextRetryTime = nextRetryTime;
		ExtraProperties = new ExtraPropertyDictionary();
		this.SetDefaultsForExtraProperties();
	}

	public void SetCorrelationId(string correlationId)
	{
		ExtraProperties["X-Correlation-Id"] = correlationId;
	}

	public string? GetCorrelationId()
	{
		return ExtraProperties.GetOrDefault("X-Correlation-Id")?.ToString();
	}
}
