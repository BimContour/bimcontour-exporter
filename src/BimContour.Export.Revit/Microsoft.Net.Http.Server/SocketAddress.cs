using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Text;

namespace Microsoft.Net.Http.Server;

internal class SocketAddress
{
	private const int NumberOfIPv6Labels = 8;

	private const string IPv6NumberFormat = "{0:x}";

	private const string IPv6StringSeparator = ":";

	private const string IPv4StringFormat = "{0:d}.{1:d}.{2:d}.{3:d}";

	internal const int IPv6AddressSize = 28;

	internal const int IPv4AddressSize = 16;

	private const int WriteableOffset = 2;

	private int _size;

	private byte[] _buffer;

	private int _hash;

	internal byte[] Buffer => _buffer;

	internal AddressFamily Family => (AddressFamily)(_buffer[0] | (_buffer[1] << 8));

	internal int Size => _size;

	private byte this[int offset]
	{
		get
		{
			if (offset < 0 || offset >= Size)
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			return _buffer[offset];
		}
	}

	public SocketAddress(AddressFamily family, int size)
	{
		if (size < 2)
		{
			throw new ArgumentOutOfRangeException("size");
		}
		_size = size;
		_buffer = new byte[(size / IntPtr.Size + 2) * IntPtr.Size];
		_buffer[0] = (byte)family;
		_buffer[1] = (byte)((int)family >> 8);
	}

	internal int GetPort()
	{
		return ((_buffer[2] << 8) & 0xFF00) | _buffer[3];
	}

	public override bool Equals(object comparand)
	{
		if (!(comparand is SocketAddress socketAddress) || Size != socketAddress.Size)
		{
			return false;
		}
		for (int i = 0; i < Size; i++)
		{
			if (this[i] != socketAddress[i])
			{
				return false;
			}
		}
		return true;
	}

	public override int GetHashCode()
	{
		if (_hash == 0)
		{
			int num = Size & -4;
			int i;
			for (i = 0; i < num; i += 4)
			{
				_hash ^= _buffer[i] | (_buffer[i + 1] << 8) | (_buffer[i + 2] << 16) | (_buffer[i + 3] << 24);
			}
			if ((Size & 3) != 0)
			{
				int num2 = 0;
				int num3 = 0;
				for (; i < Size; i++)
				{
					num2 |= _buffer[i] << num3;
					num3 += 8;
				}
				_hash ^= num2;
			}
		}
		return _hash;
	}

	internal IPAddress GetIPAddress()
	{
		if (Family == AddressFamily.InterNetworkV6)
		{
			return GetIpv6Address();
		}
		if (Family == AddressFamily.InterNetwork)
		{
			return GetIPv4Address();
		}
		return null;
	}

	private IPAddress GetIpv6Address()
	{
		byte[] array = new byte[16];
		Array.Copy(_buffer, 8, array, 0, 16);
		return new IPAddress(array);
	}

	private IPAddress GetIPv4Address()
	{
		return new IPAddress(new byte[4]
		{
			_buffer[4],
			_buffer[5],
			_buffer[6],
			_buffer[7]
		});
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 2; i < Size; i++)
		{
			if (i > 2)
			{
				stringBuilder.Append(",");
			}
			stringBuilder.Append(this[i].ToString(NumberFormatInfo.InvariantInfo));
		}
		return Family.ToString() + ":" + Size.ToString(NumberFormatInfo.InvariantInfo) + ":{" + stringBuilder.ToString() + "}";
	}

	internal string GetIPAddressString()
	{
		if (Family == AddressFamily.InterNetworkV6)
		{
			return GetIpv6AddressString();
		}
		if (Family == AddressFamily.InterNetwork)
		{
			return GetIPv4AddressString();
		}
		return null;
	}

	private string GetIPv4AddressString()
	{
		return string.Format(CultureInfo.InvariantCulture, "{0:d}.{1:d}.{2:d}.{3:d}", _buffer[4], _buffer[5], _buffer[6], _buffer[7]);
	}

	private unsafe string GetIpv6AddressString()
	{
		fixed (byte* buffer = _buffer)
		{
			ushort* ptr = stackalloc ushort[8];
			int num = 0;
			for (int i = 8; i < 24; i += 2)
			{
				ptr[num++] = (ushort)((buffer[i] << 8) | buffer[i + 1]);
			}
			return GetIPv6AddressString(ptr);
		}
	}

	private unsafe static string GetIPv6AddressString(ushort* numbers)
	{
		KeyValuePair<int, int> keyValuePair = FindCompressionRange(numbers);
		bool flag = ShouldHaveIpv4Embedded(numbers);
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < 8; i++)
		{
			if (flag && i == 6)
			{
				stringBuilder.Append(":");
				stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "{0:d}.{1:d}.{2:d}.{3:d}", numbers[i] >> 8, numbers[i] & 0xFF, numbers[i + 1] >> 8, numbers[i + 1] & 0xFF));
				break;
			}
			if (keyValuePair.Key == i)
			{
				stringBuilder.Append(":");
			}
			if (keyValuePair.Key <= i && keyValuePair.Value == 7)
			{
				stringBuilder.Append(":");
				break;
			}
			if (keyValuePair.Key > i || i > keyValuePair.Value)
			{
				if (i != 0)
				{
					stringBuilder.Append(":");
				}
				stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "{0:x}", new object[1] { numbers[i] }));
			}
		}
		return stringBuilder.ToString();
	}

	private unsafe static KeyValuePair<int, int> FindCompressionRange(ushort* numbers)
	{
		int num = 0;
		int num2 = -1;
		int num3 = 0;
		for (int i = 0; i < 8; i++)
		{
			if (numbers[i] == 0)
			{
				num3++;
				if (num3 > num)
				{
					num = num3;
					num2 = i - num3 + 1;
				}
			}
			else
			{
				num3 = 0;
			}
		}
		if (num >= 2)
		{
			return new KeyValuePair<int, int>(num2, num2 + num - 1);
		}
		return new KeyValuePair<int, int>(-1, -1);
	}

	private unsafe static bool ShouldHaveIpv4Embedded(ushort* numbers)
	{
		if (*numbers == 0 && numbers[1] == 0 && numbers[2] == 0 && numbers[3] == 0 && numbers[6] != 0)
		{
			if (numbers[4] == 0 && (numbers[5] == 0 || numbers[5] == ushort.MaxValue))
			{
				return true;
			}
			if (numbers[4] == ushort.MaxValue && numbers[5] == 0)
			{
				return true;
			}
		}
		if (numbers[4] == 0 && numbers[5] == 24318)
		{
			return true;
		}
		return false;
	}
}
