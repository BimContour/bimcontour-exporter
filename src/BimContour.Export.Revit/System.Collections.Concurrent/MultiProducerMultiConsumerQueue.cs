using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;

namespace System.Collections.Concurrent;

[DebuggerDisplay("Count = {Count}")]
internal sealed class MultiProducerMultiConsumerQueue<T> : ConcurrentQueue<T>, IProducerConsumerQueue<T>, IEnumerable<T>, IEnumerable
{
	bool IProducerConsumerQueue<T>.IsEmpty => IsEmpty;

	int IProducerConsumerQueue<T>.Count => Count;

	void IProducerConsumerQueue<T>.Enqueue(T item)
	{
		Enqueue(item);
	}

	bool IProducerConsumerQueue<T>.TryDequeue([_003Cf4f5f2aa_002Dfdc0_002D4274_002D94a7_002Def43d0100ed5_003EMaybeNullWhen(false)] out T result)
	{
		return TryDequeue(out result);
	}

	int IProducerConsumerQueue<T>.GetCountSafe(object syncObj)
	{
		return Count;
	}
}
