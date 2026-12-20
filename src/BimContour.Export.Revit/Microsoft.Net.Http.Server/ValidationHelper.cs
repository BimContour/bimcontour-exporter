using System;
using System.Globalization;

namespace Microsoft.Net.Http.Server;

internal static class ValidationHelper
{
	public static string ExceptionMessage(Exception exception)
	{
		if (exception == null)
		{
			return string.Empty;
		}
		if (exception.InnerException == null)
		{
			return exception.Message;
		}
		return exception.Message + " (" + ExceptionMessage(exception.InnerException) + ")";
	}

	public static string ToString(object objectValue)
	{
		if (objectValue == null)
		{
			return "(null)";
		}
		if (objectValue is string && ((string)objectValue).Length == 0)
		{
			return "(string.empty)";
		}
		if (objectValue is Exception)
		{
			return ExceptionMessage(objectValue as Exception);
		}
		if (objectValue is IntPtr)
		{
			return "0x" + ((IntPtr)objectValue).ToString("x");
		}
		return objectValue.ToString();
	}

	public static string HashString(object objectValue)
	{
		if (objectValue == null)
		{
			return "(null)";
		}
		if (objectValue is string && ((string)objectValue).Length == 0)
		{
			return "(string.empty)";
		}
		return objectValue.GetHashCode().ToString(NumberFormatInfo.InvariantInfo);
	}
}
