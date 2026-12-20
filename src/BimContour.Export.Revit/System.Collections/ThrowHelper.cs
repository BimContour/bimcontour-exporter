using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System.Collections;

internal static class ThrowHelper
{
	[_003C827fbed1_002Def98_002D4bbe_002D9fdd_002Daec5b94fa338_003EDoesNotReturn]
	internal static void ThrowKeyNotFound<TKey>(TKey key)
	{
		throw new KeyNotFoundException(_003C827fbed1_002Def98_002D4bbe_002D9fdd_002Daec5b94fa338_003ESR.Format(_003C827fbed1_002Def98_002D4bbe_002D9fdd_002Daec5b94fa338_003ESR.Arg_KeyNotFoundWithKey, key));
	}

	[_003C827fbed1_002Def98_002D4bbe_002D9fdd_002Daec5b94fa338_003EDoesNotReturn]
	internal static void ThrowDuplicateKey<TKey>(TKey key)
	{
		throw new ArgumentException(_003C827fbed1_002Def98_002D4bbe_002D9fdd_002Daec5b94fa338_003ESR.Format(_003C827fbed1_002Def98_002D4bbe_002D9fdd_002Daec5b94fa338_003ESR.Argument_AddingDuplicate, key), "key");
	}

	[_003C827fbed1_002Def98_002D4bbe_002D9fdd_002Daec5b94fa338_003EDoesNotReturn]
	internal static void ThrowConcurrentOperation()
	{
		throw new InvalidOperationException(_003C827fbed1_002Def98_002D4bbe_002D9fdd_002Daec5b94fa338_003ESR.InvalidOperation_ConcurrentOperationsNotSupported);
	}

	[_003C827fbed1_002Def98_002D4bbe_002D9fdd_002Daec5b94fa338_003EDoesNotReturn]
	internal static void ThrowIndexArgumentOutOfRange()
	{
		throw new ArgumentOutOfRangeException("index");
	}

	[_003C827fbed1_002Def98_002D4bbe_002D9fdd_002Daec5b94fa338_003EDoesNotReturn]
	internal static void ThrowVersionCheckFailed()
	{
		throw new InvalidOperationException(_003C827fbed1_002Def98_002D4bbe_002D9fdd_002Daec5b94fa338_003ESR.InvalidOperation_EnumFailedVersion);
	}

	public static void ThrowIfNegative(int value, [CallerArgumentExpression("value")] string paramName = null)
	{
		if (value < 0)
		{
			ThrowNegative(value, paramName);
		}
	}

	public static void ThrowIfGreaterThan<T>(T value, T other, [CallerArgumentExpression("value")] string paramName = null) where T : IComparable<T>
	{
		if (value.CompareTo(other) > 0)
		{
			ThrowGreater(value, other, paramName);
		}
	}

	public static void ThrowIfLessThan<T>(T value, T other, [CallerArgumentExpression("value")] string paramName = null) where T : IComparable<T>
	{
		if (value.CompareTo(other) < 0)
		{
			ThrowLess(value, other, paramName);
		}
	}

	[_003C827fbed1_002Def98_002D4bbe_002D9fdd_002Daec5b94fa338_003EDoesNotReturn]
	private static void ThrowNull(string paramName)
	{
		throw new ArgumentNullException(paramName);
	}

	[_003C827fbed1_002Def98_002D4bbe_002D9fdd_002Daec5b94fa338_003EDoesNotReturn]
	private static void ThrowNegative(int value, string paramName)
	{
		throw new ArgumentOutOfRangeException(paramName, value, _003C827fbed1_002Def98_002D4bbe_002D9fdd_002Daec5b94fa338_003ESR.Format(_003C827fbed1_002Def98_002D4bbe_002D9fdd_002Daec5b94fa338_003ESR.ArgumentOutOfRange_Generic_MustBeNonNegative, paramName, value));
	}

	[_003C827fbed1_002Def98_002D4bbe_002D9fdd_002Daec5b94fa338_003EDoesNotReturn]
	private static void ThrowGreater<T>(T value, T other, string paramName)
	{
		throw new ArgumentOutOfRangeException(paramName, value, _003C827fbed1_002Def98_002D4bbe_002D9fdd_002Daec5b94fa338_003ESR.Format(_003C827fbed1_002Def98_002D4bbe_002D9fdd_002Daec5b94fa338_003ESR.ArgumentOutOfRange_Generic_MustBeLessOrEqual, paramName, value, other));
	}

	[_003C827fbed1_002Def98_002D4bbe_002D9fdd_002Daec5b94fa338_003EDoesNotReturn]
	private static void ThrowLess<T>(T value, T other, string paramName)
	{
		throw new ArgumentOutOfRangeException(paramName, value, _003C827fbed1_002Def98_002D4bbe_002D9fdd_002Daec5b94fa338_003ESR.Format(_003C827fbed1_002Def98_002D4bbe_002D9fdd_002Daec5b94fa338_003ESR.ArgumentOutOfRange_Generic_MustBeGreaterOrEqual, paramName, value, other));
	}
}
