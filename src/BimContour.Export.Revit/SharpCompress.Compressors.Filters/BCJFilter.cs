using System.IO;

namespace SharpCompress.Compressors.Filters;

internal class BCJFilter : Filter
{
	private static readonly bool[] MASK_TO_ALLOWED_STATUS = new bool[8] { true, true, true, false, true, false, false, false };

	private static readonly int[] MASK_TO_BIT_NUMBER = new int[8] { 0, 1, 2, 2, 3, 3, 3, 3 };

	private int _pos;

	private int _prevMask;

	public BCJFilter(bool isEncoder, Stream baseStream)
		: base(isEncoder, baseStream, 5)
	{
		_pos = 5;
	}

	private static bool Test86MsByte(byte b)
	{
		if (b != 0)
		{
			return b == byte.MaxValue;
		}
		return true;
	}

	protected override int Transform(byte[] buffer, int offset, int count)
	{
		int num = offset - 1;
		int num2 = offset + count - 5;
		int i;
		for (i = offset; i <= num2; i++)
		{
			if ((buffer[i] & 0xFE) != 232)
			{
				continue;
			}
			num = i - num;
			if ((num & -4) != 0)
			{
				_prevMask = 0;
			}
			else
			{
				_prevMask = (_prevMask << num - 1) & 7;
				if (_prevMask != 0 && (!MASK_TO_ALLOWED_STATUS[_prevMask] || Test86MsByte(buffer[i + 4 - MASK_TO_BIT_NUMBER[_prevMask]])))
				{
					num = i;
					_prevMask = (_prevMask << 1) | 1;
					continue;
				}
			}
			num = i;
			if (Test86MsByte(buffer[i + 4]))
			{
				int num3 = buffer[i + 1] | (buffer[i + 2] << 8) | (buffer[i + 3] << 16) | (buffer[i + 4] << 24);
				int num4;
				while (true)
				{
					num4 = ((!_isEncoder) ? (num3 - (_pos + i - offset)) : (num3 + (_pos + i - offset)));
					if (_prevMask == 0)
					{
						break;
					}
					int num5 = MASK_TO_BIT_NUMBER[_prevMask] * 8;
					if (!Test86MsByte((byte)(num4 >> 24 - num5)))
					{
						break;
					}
					num3 = num4 ^ ((1 << 32 - num5) - 1);
				}
				buffer[i + 1] = (byte)num4;
				buffer[i + 2] = (byte)(num4 >> 8);
				buffer[i + 3] = (byte)(num4 >> 16);
				buffer[i + 4] = (byte)(~(((num4 >> 24) & 1) - 1));
				i += 4;
			}
			else
			{
				_prevMask = (_prevMask << 1) | 1;
			}
		}
		num = i - num;
		_prevMask = (((num & -4) == 0) ? (_prevMask << num - 1) : 0);
		i -= offset;
		_pos += i;
		return i;
	}
}
