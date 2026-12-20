using System;
using System.Security.Cryptography;

namespace IdentityModel;

internal class CryptoRandom : Random
{
	public enum OutputFormat
	{
		Base64Url,
		Base64,
		Hex
	}

	private static readonly RandomNumberGenerator Rng = RandomNumberGenerator.Create();

	private readonly byte[] _uint32Buffer = new byte[4];

	public static byte[] CreateRandomKey(int length)
	{
		byte[] array = new byte[length];
		Rng.GetBytes(array);
		return array;
	}

	public static string CreateUniqueId(int length = 32, OutputFormat format = OutputFormat.Base64Url)
	{
		byte[] array = CreateRandomKey(length);
		return format switch
		{
			OutputFormat.Base64Url => Base64Url.Encode(array), 
			OutputFormat.Base64 => Convert.ToBase64String(array), 
			OutputFormat.Hex => BitConverter.ToString(array).Replace("-", ""), 
			_ => throw new ArgumentException("Invalid output format", "format"), 
		};
	}

	public CryptoRandom()
	{
	}

	public CryptoRandom(int ignoredSeed)
	{
	}

	public override int Next()
	{
		Rng.GetBytes(_uint32Buffer);
		return BitConverter.ToInt32(_uint32Buffer, 0) & 0x7FFFFFFF;
	}

	public override int Next(int maxValue)
	{
		if (maxValue < 0)
		{
			throw new ArgumentOutOfRangeException("maxValue");
		}
		return Next(0, maxValue);
	}

	public override int Next(int minValue, int maxValue)
	{
		if (minValue > maxValue)
		{
			throw new ArgumentOutOfRangeException("minValue");
		}
		if (minValue == maxValue)
		{
			return minValue;
		}
		long num = maxValue - minValue;
		uint num2;
		long num3;
		long num4;
		do
		{
			Rng.GetBytes(_uint32Buffer);
			num2 = BitConverter.ToUInt32(_uint32Buffer, 0);
			num3 = 4294967296L;
			num4 = num3 % num;
		}
		while (num2 >= num3 - num4);
		return (int)(minValue + num2 % num);
	}

	public override double NextDouble()
	{
		Rng.GetBytes(_uint32Buffer);
		return (double)BitConverter.ToUInt32(_uint32Buffer, 0) / 4294967296.0;
	}

	public override void NextBytes(byte[] buffer)
	{
		if (buffer == null)
		{
			throw new ArgumentNullException("buffer");
		}
		Rng.GetBytes(buffer);
	}
}
