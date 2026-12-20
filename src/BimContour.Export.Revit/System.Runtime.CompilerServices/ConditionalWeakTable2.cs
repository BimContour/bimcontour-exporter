using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace System.Runtime.CompilerServices;

internal sealed class ConditionalWeakTable2<TKey, TValue> where TKey : class where TValue : class?
{
	public ref struct Enumerator(ConditionalWeakTable2<TKey, TValue> owner)
	{
		private readonly ConditionalWeakTable2<TKey, TValue> owner = owner;

		private LinkedListNode<WeakReference<TKey>>? node = null;

		private TKey? key = null;

		private TValue? value = null;

		private bool isFirstMoveNextPending = true;

		public void Dispose()
		{
		}

		public bool MoveNext()
		{
			LinkedListNode<WeakReference<TKey>> linkedListNode;
			if (!isFirstMoveNextPending)
			{
				linkedListNode = node.Next;
			}
			else
			{
				linkedListNode = owner.keys.First;
				isFirstMoveNextPending = false;
			}
			while (linkedListNode != null)
			{
				LinkedListNode<WeakReference<TKey>> next = linkedListNode.Next;
				if (linkedListNode.Value.TryGetTarget(out var target) && owner.table.TryGetValue(target, out var val))
				{
					node = linkedListNode;
					key = target;
					value = val;
					return true;
				}
				owner.keys.Remove(linkedListNode);
				linkedListNode = next;
			}
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public TKey GetKey()
		{
			return key;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public TValue GetValue()
		{
			return value;
		}
	}

	private readonly ConditionalWeakTable<TKey, TValue> table = new ConditionalWeakTable<TKey, TValue>();

	private readonly LinkedList<WeakReference<TKey>> keys = new LinkedList<WeakReference<TKey>>();

	public bool TryGetValue(TKey key, [_003Cf7ebd069_002D2166_002D4a7c_002Da842_002D38698e076303_003ENotNullWhen(true)] out TValue? value)
	{
		return table.TryGetValue(key, out value);
	}

	public bool TryAdd(TKey key, TValue value)
	{
		if (!table.TryAdd(key, value))
		{
			return false;
		}
		foreach (WeakReference<TKey> key2 in keys)
		{
			if (key2.TryGetTarget(out var target) && target == key)
			{
				return true;
			}
		}
		keys.AddFirst(new WeakReference<TKey>(key));
		return true;
	}

	public TValue GetValue(TKey key, ConditionalWeakTable<TKey, TValue>.CreateValueCallback createValueCallback)
	{
		TValue value = table.GetValue(key, createValueCallback);
		foreach (WeakReference<TKey> key2 in keys)
		{
			if (key2.TryGetTarget(out var target) && target == key)
			{
				return value;
			}
		}
		keys.AddFirst(new WeakReference<TKey>(key));
		return value;
	}

	public bool Remove(TKey key)
	{
		return table.Remove(key);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public Enumerator GetEnumerator()
	{
		return new Enumerator(this);
	}
}
