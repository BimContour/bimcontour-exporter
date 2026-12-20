using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System.Collections.Generic;

[DebuggerDisplay("Count = {Count}")]
internal class Dictionary2<TKey, TValue> : IDictionary2<TKey, TValue>, IDictionary2<TKey>, IDictionary2 where TKey : IEquatable<TKey> where TValue : class?
{
	public ref struct Enumerator
	{
		private readonly Entry[] entries;

		private int index;

		private readonly int count;

		internal Enumerator(Dictionary2<TKey, TValue> dictionary)
		{
			entries = dictionary.entries;
			index = 0;
			count = dictionary.count;
		}

		public bool MoveNext()
		{
			while ((uint)index < (uint)count)
			{
				if (entries[index++].Next >= -1)
				{
					return true;
				}
			}
			index = count + 1;
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public TKey GetKey()
		{
			return entries[index - 1].Key;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public TValue GetValue()
		{
			return entries[index - 1].Value;
		}
	}

	private struct Entry
	{
		public uint HashCode;

		public int Next;

		public TKey Key;

		public TValue? Value;
	}

	private const int StartOfFreeList = -3;

	private int[] buckets;

	private Entry[] entries;

	private ulong fastModMultiplier;

	private int count;

	private int freeList;

	private int freeCount;

	public int Count
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return count - freeCount;
		}
	}

	public TValue this[TKey key]
	{
		get
		{
			ref TValue reference = ref FindValue(key);
			if (!Unsafe.IsNullRef(ref reference))
			{
				return reference;
			}
			ThrowArgumentExceptionForKeyNotFound(key);
			return null;
		}
	}

	public Dictionary2()
	{
		Initialize(0);
	}

	public void Clear()
	{
		int num = count;
		if (num > 0)
		{
			Array.Clear(buckets, 0, buckets.Length);
			count = 0;
			freeList = -1;
			freeCount = 0;
			Array.Clear(entries, 0, num);
		}
	}

	public bool ContainsKey(TKey key)
	{
		return !Unsafe.IsNullRef(ref FindValue(key));
	}

	public bool TryGetValue(TKey key, [_003Cf7ebd069_002D2166_002D4a7c_002Da842_002D38698e076303_003EMaybeNullWhen(false)] out TValue value)
	{
		ref TValue reference = ref FindValue(key);
		if (!Unsafe.IsNullRef(ref reference))
		{
			value = reference;
			return true;
		}
		value = null;
		return false;
	}

	public bool TryRemove(TKey key)
	{
		uint hashCode = (uint)key.GetHashCode();
		ref int bucket = ref GetBucket(hashCode);
		Entry[] array = entries;
		int num = -1;
		int num2 = bucket - 1;
		while (num2 >= 0)
		{
			ref Entry reference = ref array[num2];
			if (reference.HashCode == hashCode)
			{
				ref TKey key2 = ref reference.Key;
				TKey other = key;
				if (key2.Equals(other))
				{
					if (num < 0)
					{
						bucket = reference.Next + 1;
					}
					else
					{
						array[num].Next = reference.Next;
					}
					reference.Next = -3 - freeList;
					reference.Key = default;
					reference.Value = null;
					freeList = num2;
					freeCount++;
					return true;
				}
			}
			num = num2;
			num2 = reference.Next;
		}
		return false;
	}

	public ref TValue? GetOrAddValueRef(TKey key)
	{
		Entry[] array = entries;
		uint hashCode = (uint)key.GetHashCode();
		ref int bucket = ref GetBucket(hashCode);
		int num = bucket - 1;
		while ((uint)num < (uint)array.Length)
		{
			if (array[num].HashCode == hashCode)
			{
				ref TKey key2 = ref array[num].Key;
				TKey other = key;
				if (key2.Equals(other))
				{
					return ref array[num].Value;
				}
			}
			num = array[num].Next;
		}
		int num2;
		if (freeCount > 0)
		{
			num2 = freeList;
			freeList = -3 - array[freeList].Next;
			freeCount--;
		}
		else
		{
			int num3 = count;
			if (num3 == array.Length)
			{
				Resize();
				bucket = ref GetBucket(hashCode);
			}
			num2 = num3;
			count = num3 + 1;
			array = entries;
		}
		ref Entry reference = ref array[num2];
		reference.HashCode = hashCode;
		reference.Next = bucket - 1;
		reference.Key = key;
		reference.Value = null;
		bucket = num2 + 1;
		return ref reference.Value;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public Enumerator GetEnumerator()
	{
		return new Enumerator(this);
	}

	private unsafe ref TValue FindValue(TKey key)
	{
		ref Entry reference = ref *(Entry*)null;
		uint hashCode = (uint)key.GetHashCode();
		int bucket = GetBucket(hashCode);
		Entry[] array = entries;
		bucket--;
		while ((uint)bucket < (uint)array.Length)
		{
			reference = ref array[bucket];
			if (reference.HashCode == hashCode)
			{
				ref TKey key2 = ref reference.Key;
				TKey other = key;
				if (key2.Equals(other))
				{
					return ref reference.Value;
				}
			}
			bucket = reference.Next;
		}
		return ref *(TValue*)null;
	}

	[_003Cf7ebd069_002D2166_002D4a7c_002Da842_002D38698e076303_003EMemberNotNull(new string[] { "buckets", "entries" })]
	private void Initialize(int capacity)
	{
		int prime = HashHelpers.GetPrime(capacity);
		int[] array = new int[prime];
		Entry[] array2 = new Entry[prime];
		freeList = -1;
		fastModMultiplier = HashHelpers.GetFastModMultiplier((uint)prime);
		buckets = array;
		entries = array2;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void Resize()
	{
		int num = HashHelpers.ExpandPrime(count);
		Entry[] array = new Entry[num];
		int num2 = count;
		Array.Copy(entries, array, num2);
		buckets = new int[num];
		fastModMultiplier = HashHelpers.GetFastModMultiplier((uint)num);
		for (int i = 0; i < num2; i++)
		{
			if (array[i].Next >= -1)
			{
				ref int bucket = ref GetBucket(array[i].HashCode);
				array[i].Next = bucket - 1;
				bucket = i + 1;
			}
		}
		entries = array;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private ref int GetBucket(uint hashCode)
	{
		int[] array = buckets;
		return ref array[HashHelpers.FastMod(hashCode, (uint)array.Length, fastModMultiplier)];
	}

	private static void ThrowArgumentExceptionForKeyNotFound(TKey key)
	{
		throw new ArgumentException($"The target key {key} was not present in the dictionary");
	}
}
