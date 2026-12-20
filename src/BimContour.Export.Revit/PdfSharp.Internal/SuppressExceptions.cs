using System;

namespace PdfSharp.Internal;

internal class SuppressExceptions
{
	public bool ErrorOccurred { get; private set; }

	public static void HandleError(SuppressExceptions? suppressExceptions, Action throwException)
	{
		if (suppressExceptions == null)
		{
			throwException();
		}
		suppressExceptions.ErrorOccurred = true;
	}

	public static bool HasError(SuppressExceptions? suppressExceptions)
	{
		return suppressExceptions?.ErrorOccurred ?? false;
	}
}
