using System;
using System.Diagnostics.CodeAnalysis;

namespace PdfSharp.Diagnostics;

internal static class NRT
{
	[_003Ce31d1866_002Dd487_002D4be8_002Dbf22_002Dae87a43fb8c5_003EDoesNotReturn]
	public static void ThrowOnNull(string? message = null)
	{
		throw new InvalidOperationException(message ?? "Expression must not be null here.");
	}

	[_003Ce31d1866_002Dd487_002D4be8_002Dbf22_002Dae87a43fb8c5_003EDoesNotReturn]
	public static TResult ThrowOnNull<TResult>(string? message = null)
	{
		throw new InvalidOperationException(message ?? ("'" + typeof(TResult).Name + "' must not be null here."));
	}

	[_003Ce31d1866_002Dd487_002D4be8_002Dbf22_002Dae87a43fb8c5_003EDoesNotReturn]
	public static TResult ThrowOnNull<TResult, TType>(string? message = null)
	{
		throw new InvalidOperationException(message ?? ("'" + typeof(TType).Name + "' must not be null here."));
	}
}
