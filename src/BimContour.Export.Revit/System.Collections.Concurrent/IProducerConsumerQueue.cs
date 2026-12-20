using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace System.Collections.Concurrent;

internal interface IProducerConsumerQueue<T> : IEnumerable<T>, IEnumerable
{
	bool IsEmpty { get; }

	int Count { get; }

	void Enqueue(T item);

	bool TryDequeue([_003Cf4f5f2aa_002Dfdc0_002D4274_002D94a7_002Def43d0100ed5_003EMaybeNullWhen(false)] out T result);

	int GetCountSafe(object syncObj);
}
