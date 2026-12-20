using System.Diagnostics;

namespace System.Text;

internal static class _003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EUnicodeDebug
{
	[Conditional("DEBUG")]
	internal static void AssertIsBmpCodePoint(uint codePoint)
	{
		_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EUnicodeUtility.IsBmpCodePoint(codePoint);
	}

	[Conditional("DEBUG")]
	internal static void AssertIsHighSurrogateCodePoint(uint codePoint)
	{
		_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EUnicodeUtility.IsHighSurrogateCodePoint(codePoint);
	}

	[Conditional("DEBUG")]
	internal static void AssertIsLowSurrogateCodePoint(uint codePoint)
	{
		_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EUnicodeUtility.IsLowSurrogateCodePoint(codePoint);
	}

	[Conditional("DEBUG")]
	internal static void AssertIsValidCodePoint(uint codePoint)
	{
		_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EUnicodeUtility.IsValidCodePoint(codePoint);
	}

	[Conditional("DEBUG")]
	internal static void AssertIsValidScalar(uint scalarValue)
	{
		_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EUnicodeUtility.IsValidUnicodeScalar(scalarValue);
	}

	[Conditional("DEBUG")]
	internal static void AssertIsValidSupplementaryPlaneScalar(uint scalarValue)
	{
		if (_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EUnicodeUtility.IsValidUnicodeScalar(scalarValue))
		{
			_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EUnicodeUtility.IsBmpCodePoint(scalarValue);
		}
	}

	private static string ToHexString(uint codePoint)
	{
		return FormattableString.Invariant($"U+{codePoint:X4}");
	}
}
