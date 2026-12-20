namespace System.Collections.Generic;

internal interface IDictionary2
{
	int Count { get; }

	void Clear();
}
internal interface IDictionary2<in TKey, out TValue> : IDictionary2<TKey>, IDictionary2 where TKey : IEquatable<TKey> where TValue : class?
{
	TValue this[TKey key] { get; }
}
internal interface IDictionary2<in TKey> : IDictionary2 where TKey : IEquatable<TKey>
{
	bool TryRemove(TKey key);
}
