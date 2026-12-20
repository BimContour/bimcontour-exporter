using System;
using System.Diagnostics.CodeAnalysis;

namespace PdfSharp.Internal;

internal static class TH
{
	[_003Ce31d1866_002Dd487_002D4be8_002Dbf22_002Dae87a43fb8c5_003EDoesNotReturn]
	public static void ThrowInvalidOperationException_ToDo(string? info = null)
	{
		throw new InvalidOperationException((info == null) ? "Here is something to do." : ("Here is something to do: " + info));
	}

	[_003Ce31d1866_002Dd487_002D4be8_002Dbf22_002Dae87a43fb8c5_003EDoesNotReturn]
	internal static void ThrowInvalidOperationException_HandleIsNotPinned()
	{
		throw new Exception();
	}
}
