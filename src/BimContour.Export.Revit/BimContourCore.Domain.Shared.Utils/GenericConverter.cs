using System;
using System.Globalization;

namespace BimContourCore.Domain.Shared.Utils;

internal class GenericConverter
{
	public static bool TryConvert<T, TV>(T source, out TV output) where T : IConvertible
	{
		bool result = false;
		try
		{
			Type typeFromHandle = typeof(TV);
			output = (TV)Convert.ChangeType(source, typeFromHandle, CultureInfo.InvariantCulture);
			result = true;
		}
		catch (Exception ex) when (ex is InvalidCastException || ex is FormatException || ex is OverflowException)
		{
			output = default;
		}
		return result;
	}

	public static bool TryConvert<T>(object source, out T output) where T : struct
	{
		bool result = false;
		try
		{
			Type typeFromHandle = typeof(T);
			output = (T)Convert.ChangeType(source, typeFromHandle, CultureInfo.InvariantCulture);
			result = true;
		}
		catch (Exception ex) when (ex is InvalidCastException || ex is FormatException || ex is OverflowException)
		{
			output = default;
		}
		return result;
	}
}
