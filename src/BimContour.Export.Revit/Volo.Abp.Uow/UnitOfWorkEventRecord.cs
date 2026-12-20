using System;
using System.Collections.Generic;

namespace Volo.Abp.Uow;

internal class UnitOfWorkEventRecord
{
	public object EventData { get; }

	public Type EventType { get; }

	public long EventOrder { get; protected set; }

	public bool UseOutbox { get; }

	public Dictionary<string, object> Properties { get; } = new Dictionary<string, object>();

	public UnitOfWorkEventRecord(Type eventType, object eventData, long eventOrder, bool useOutbox = true)
	{
		EventType = eventType;
		EventData = eventData;
		EventOrder = eventOrder;
		UseOutbox = useOutbox;
	}

	public void SetOrder(long order)
	{
		EventOrder = order;
	}
}
