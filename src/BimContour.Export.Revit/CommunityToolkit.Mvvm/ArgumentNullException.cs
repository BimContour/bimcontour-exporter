using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace CommunityToolkit.Mvvm;

internal sealed class ArgumentNullException
{
	public static class For<T>
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void ThrowIfNull([_003Cf7ebd069_002D2166_002D4a7c_002Da842_002D38698e076303_003ENotNull] T? argument, [_003Cf7ebd069_002D2166_002D4a7c_002Da842_002D38698e076303_003ECallerArgumentExpression("argument")] string? paramName = null)
		{
			if (argument == null)
			{
				Throw(paramName);
			}
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void ThrowIfNull([_003Cf7ebd069_002D2166_002D4a7c_002Da842_002D38698e076303_003ENotNull] object? argument, [_003Cf7ebd069_002D2166_002D4a7c_002Da842_002D38698e076303_003ECallerArgumentExpression("argument")] string? paramName = null)
	{
		if (argument == null)
		{
			Throw(paramName);
		}
	}

	[_003Cf7ebd069_002D2166_002D4a7c_002Da842_002D38698e076303_003EDoesNotReturn]
	private static void Throw(string? paramName)
	{
		throw new System.ArgumentNullException(paramName);
	}
}
