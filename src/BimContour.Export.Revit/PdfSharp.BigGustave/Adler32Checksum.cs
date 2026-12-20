using System.Collections.Generic;

namespace PdfSharp.BigGustave;

internal static class Adler32Checksum
{
	private const int AdlerModulus = 65521;

	public static int Calculate(IEnumerable<byte> data, int length = -1)
	{
		int num = 1;
		int num2 = 0;
		int num3 = 0;
		foreach (byte datum in data)
		{
			if (length > 0 && num3 == length)
			{
				break;
			}
			num = (num + datum) % 65521;
			num2 = (num + num2) % 65521;
			num3++;
		}
		return (num2 << 16) + num;
	}
}
