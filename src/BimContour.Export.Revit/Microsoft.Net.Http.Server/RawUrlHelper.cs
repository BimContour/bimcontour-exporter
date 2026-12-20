using System;

namespace Microsoft.Net.Http.Server;

internal static class RawUrlHelper
{
	public static ArraySegment<byte> GetPath(byte[] raw)
	{
		int num = 0;
		if (raw[0] != 47 && (raw.Length != 1 || raw[0] != 42))
		{
			int num2 = FindHttpOrHttps(raw);
			if (num2 <= 0)
			{
				throw new InvalidOperationException("Invalid URI format");
			}
			num = Find(raw, num2, '/');
			if (num == -1)
			{
				num = raw.Length;
			}
		}
		int i;
		for (i = num + 1; i < raw.Length && raw[i] != 63; i++)
		{
		}
		return new ArraySegment<byte>(raw, num, i - num);
	}

	private static int FindHttpOrHttps(byte[] raw)
	{
		if (raw.Length < 7)
		{
			return 0;
		}
		if (raw[0] != 104 && raw[0] != 72)
		{
			return 0;
		}
		if (raw[1] != 116 && raw[1] != 84)
		{
			return 0;
		}
		if (raw[2] != 116 && raw[2] != 84)
		{
			return 0;
		}
		if (raw[3] != 112 && raw[3] != 80)
		{
			return 0;
		}
		if (raw[4] == 58)
		{
			if (raw[5] != 47 || raw[6] != 47)
			{
				return 0;
			}
			return 7;
		}
		if (raw[4] == 115 || raw[4] == 83)
		{
			if (raw.Length < 8)
			{
				return 0;
			}
			if (raw[5] != 58 || raw[6] != 47 || raw[7] != 47)
			{
				return 0;
			}
			return 8;
		}
		return 0;
	}

	private static int Find(byte[] raw, int begin, char target)
	{
		for (int i = begin; i < raw.Length; i++)
		{
			if (raw[i] == target)
			{
				return i;
			}
		}
		return -1;
	}
}
