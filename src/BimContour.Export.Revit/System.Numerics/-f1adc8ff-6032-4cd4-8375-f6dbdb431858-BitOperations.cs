using System.Runtime.CompilerServices;

namespace System.Numerics;

internal static class _003Cf1adc8ff_002D6032_002D4cd4_002D8375_002Df6dbdb431858_003EBitOperations
{
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint RotateLeft(uint value, int offset)
	{
		return (value << offset) | (value >> 32 - offset);
	}
}
