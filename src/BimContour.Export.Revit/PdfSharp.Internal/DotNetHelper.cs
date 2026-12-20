using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

namespace PdfSharp.Internal;

internal static class DotNetHelper
{
	public static BigInteger CreateBigInteger(ReadOnlySpan<byte> value, bool isUnsigned = false, bool isBigEndian = false)
	{
		byte[] array = value.ToArray();
		if (isBigEndian)
		{
			array = Enumerable.Reverse(array).ToArray();
		}
		if (isUnsigned && array.Length != 0 && (array.Last() & 0x80) > 0)
		{
			array = ((IEnumerable<byte>)array).Append((byte)0).ToArray();
		}
		return new BigInteger(array);
	}
}
