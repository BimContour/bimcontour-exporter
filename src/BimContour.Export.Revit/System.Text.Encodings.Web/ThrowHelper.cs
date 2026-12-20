using System.Diagnostics.CodeAnalysis;

namespace System.Text.Encodings.Web;

internal static class ThrowHelper
{
	[_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EDoesNotReturn]
	internal static void ThrowArgumentNullException(ExceptionArgument argument)
	{
		throw new ArgumentNullException(GetArgumentName(argument));
	}

	[_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EDoesNotReturn]
	internal static void ThrowArgumentOutOfRangeException(ExceptionArgument argument)
	{
		throw new ArgumentOutOfRangeException(GetArgumentName(argument));
	}

	private static string GetArgumentName(ExceptionArgument argument)
	{
		return argument.ToString();
	}
}
