using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace System.Collections;

internal static class _003Cf1adc8ff_002D6032_002D4cd4_002D8375_002Df6dbdb431858_003EThrowHelper
{
	[_003Cf1adc8ff_002D6032_002D4cd4_002D8375_002Df6dbdb431858_003EDoesNotReturn]
	public static void ThrowIfDestinationTooSmall()
	{
		throw new ArgumentException(_003Cf1adc8ff_002D6032_002D4cd4_002D8375_002Df6dbdb431858_003ESR.CapacityMustBeGreaterThanOrEqualToCount, "destination");
	}

	[_003Cf1adc8ff_002D6032_002D4cd4_002D8375_002Df6dbdb431858_003EDoesNotReturn]
	public static void ThrowArgumentNullException(string paramName)
	{
		throw new ArgumentNullException(paramName);
	}

	[_003Cf1adc8ff_002D6032_002D4cd4_002D8375_002Df6dbdb431858_003EDoesNotReturn]
	public static void ThrowKeyNotFoundException()
	{
		throw new KeyNotFoundException();
	}

	[_003Cf1adc8ff_002D6032_002D4cd4_002D8375_002Df6dbdb431858_003EDoesNotReturn]
	public static void ThrowKeyNotFoundException<TKey>(TKey key)
	{
		throw new KeyNotFoundException(_003Cf1adc8ff_002D6032_002D4cd4_002D8375_002Df6dbdb431858_003ESR.Format(_003Cf1adc8ff_002D6032_002D4cd4_002D8375_002Df6dbdb431858_003ESR.Arg_KeyNotFoundWithKey, key));
	}

	[_003Cf1adc8ff_002D6032_002D4cd4_002D8375_002Df6dbdb431858_003EDoesNotReturn]
	public static void ThrowInvalidOperationException()
	{
		throw new InvalidOperationException();
	}

	[_003Cf1adc8ff_002D6032_002D4cd4_002D8375_002Df6dbdb431858_003EDoesNotReturn]
	internal static void ThrowIncompatibleComparer()
	{
		throw new InvalidOperationException(_003Cf1adc8ff_002D6032_002D4cd4_002D8375_002Df6dbdb431858_003ESR.InvalidOperation_IncompatibleComparer);
	}
}
