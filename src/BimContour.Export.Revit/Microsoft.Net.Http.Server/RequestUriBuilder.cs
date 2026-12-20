using System;
using System.Text;

namespace Microsoft.Net.Http.Server;

internal static class RequestUriBuilder
{
	private static readonly Encoding UTF8 = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true);

	public static string DecodeAndUnescapePath(byte[] rawUrlBytes)
	{
		if (rawUrlBytes == null)
		{
			throw new ArgumentNullException("rawUrlBytes");
		}
		if (rawUrlBytes.Length == 0)
		{
			throw new ArgumentException("Length of the URL cannot be zero.", "rawUrlBytes");
		}
		ArraySegment<byte> arraySegment = Unescape(RawUrlHelper.GetPath(rawUrlBytes));
		return UTF8.GetString(arraySegment.Array, arraySegment.Offset, arraySegment.Count);
	}

	private static ArraySegment<byte> Unescape(ArraySegment<byte> rawPath)
	{
		int num = rawPath.Offset;
		int writer = rawPath.Offset;
		int num2 = rawPath.Offset + rawPath.Count;
		byte[] array = rawPath.Array;
		while (num != num2)
		{
			if (rawPath.Array[num] == 37)
			{
				int reader = num;
				if (!DecodeCore(ref reader, ref writer, num2, array))
				{
					Copy(num, reader, ref writer, array);
				}
				num = reader;
			}
			else
			{
				array[writer++] = array[num++];
			}
		}
		return new ArraySegment<byte>(array, rawPath.Offset, writer - rawPath.Offset);
	}

	private static bool DecodeCore(ref int reader, ref int writer, int end, byte[] buffer)
	{
		int? num = UnescapePercentEncoding(ref reader, end, buffer);
		if (!num.HasValue)
		{
			return false;
		}
		if (num == 0)
		{
			throw new InvalidOperationException("The path contains null characters.");
		}
		if (num <= 127)
		{
			buffer[writer++] = (byte)num.Value;
			return true;
		}
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int num6 = 1;
		int num7 = 0;
		if ((num & 0xE0) == 192)
		{
			num5 = num.Value & 0x1F;
			num6 = 2;
			num7 = 128;
		}
		else if ((num & 0xF0) == 224)
		{
			num5 = num.Value & 0xF;
			num6 = 3;
			num7 = 2048;
		}
		else
		{
			if ((num & 0xF8) != 240)
			{
				return false;
			}
			num5 = num.Value & 7;
			num6 = 4;
			num7 = 65536;
		}
		int num8 = num6 - 1;
		while (num8 > 0)
		{
			if (reader == buffer.Length)
			{
				return false;
			}
			int scan = reader;
			int? num9 = UnescapePercentEncoding(ref scan, end, buffer);
			if (!num9.HasValue)
			{
				return false;
			}
			if ((num9 & 0xC0) != 128)
			{
				return false;
			}
			num5 = (num5 << 6) | (num9.Value & 0x3F);
			num8--;
			if (num8 == 1 && num5 >= 864 && num5 <= 895)
			{
				return false;
			}
			if (num8 == 2 && num5 >= 272)
			{
				return false;
			}
			reader = scan;
			if (num6 - num8 == 2)
			{
				num2 = num9.Value;
			}
			else if (num6 - num8 == 3)
			{
				num3 = num9.Value;
			}
			else if (num6 - num8 == 4)
			{
				num4 = num9.Value;
			}
		}
		if (num5 < num7)
		{
			return false;
		}
		if (num6 > 0)
		{
			buffer[writer++] = (byte)num.Value;
		}
		if (num6 > 1)
		{
			buffer[writer++] = (byte)num2;
		}
		if (num6 > 2)
		{
			buffer[writer++] = (byte)num3;
		}
		if (num6 > 3)
		{
			buffer[writer++] = (byte)num4;
		}
		return true;
	}

	private static void Copy(int begin, int end, ref int writer, byte[] buffer)
	{
		while (begin != end)
		{
			buffer[writer++] = buffer[begin++];
		}
	}

	private static int? UnescapePercentEncoding(ref int scan, int end, byte[] buffer)
	{
		if (buffer[scan++] != 37)
		{
			return -1;
		}
		int scan2 = scan;
		int? num = ReadHex(ref scan2, end, buffer);
		if (!num.HasValue)
		{
			return null;
		}
		int? num2 = ReadHex(ref scan2, end, buffer);
		if (!num2.HasValue)
		{
			return null;
		}
		if (SkipUnescape(num.Value, num2.Value))
		{
			return null;
		}
		scan = scan2;
		return (num.Value << 4) + num2.Value;
	}

	private static int? ReadHex(ref int scan, int end, byte[] buffer)
	{
		if (scan == end)
		{
			return null;
		}
		byte b = buffer[scan++];
		if ((b < 48 || b > 57) && (b < 65 || b > 70) && (b < 97 || b > 102))
		{
			return null;
		}
		if (b <= 57)
		{
			return b - 48;
		}
		if (b <= 70)
		{
			return b - 65 + 10;
		}
		return b - 97 + 10;
	}

	private static bool SkipUnescape(int value1, int value2)
	{
		if (value1 == 2 && value2 == 15)
		{
			return true;
		}
		return false;
	}
}
