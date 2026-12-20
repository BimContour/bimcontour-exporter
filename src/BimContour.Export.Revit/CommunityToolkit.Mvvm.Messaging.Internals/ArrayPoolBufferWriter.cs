using System;
using System.Buffers;
using System.Runtime.CompilerServices;

namespace CommunityToolkit.Mvvm.Messaging.Internals;

internal ref struct ArrayPoolBufferWriter<T>
{
	private const int DefaultInitialBufferSize = 128;

	private T[] array;

	private Span<T> span;

	private int index;

	public ReadOnlySpan<T> Span
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return span.Slice(0, index);
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static ArrayPoolBufferWriter<T> Create()
	{
		ArrayPoolBufferWriter<T> result = default;
		result.span = (result.array = ArrayPool<T>.Shared.Rent(128));
		result.index = 0;
		return result;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void Add(T item)
	{
		Span<T> span = this.span;
		int num = index;
		if ((uint)num < (uint)span.Length)
		{
			span[num] = item;
			index = num + 1;
		}
		else
		{
			ResizeBufferAndAdd(item);
		}
	}

	public void Reset()
	{
		Array.Clear(array, 0, index);
		index = 0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ResizeBufferAndAdd(T item)
	{
		T[] destinationArray = ArrayPool<T>.Shared.Rent(index << 2);
		Array.Copy(array, 0, destinationArray, 0, index);
		Array.Clear(array, 0, index);
		ArrayPool<T>.Shared.Return(array);
		span = (array = destinationArray);
		span[index++] = item;
	}

	public void Dispose()
	{
		Array.Clear(array, 0, index);
		ArrayPool<T>.Shared.Return(array);
	}
}
