using System;
using System.Security.Cryptography;
using System.Text;

namespace BimContourCore.Domain.Shared.Hashes;

internal class HashGenerator
{
	public static string ComputeSha256Hash(string rawData)
	{
		using SHA256 sHA = SHA256.Create();
		byte[] array = sHA.ComputeHash(Encoding.UTF8.GetBytes(rawData));
		return ToHexString(array, Casing.Lower);
	}

	private static string ToHexString(ReadOnlySpan<byte> bytes, Casing casing = Casing.Upper)
	{
		scoped Span<char> span = default;
		if (bytes.Length > 16)
		{
			char[] array = new char[bytes.Length * 2];
			span = MemoryExtensions.AsSpan(array);
		}
		else
		{
			span = stackalloc char[bytes.Length * 2];
		}
		int num = 0;
		ReadOnlySpan<byte> readOnlySpan = bytes;
		for (int i = 0; i < readOnlySpan.Length; i++)
		{
			byte value = readOnlySpan[i];
			ToCharsBuffer(value, span, num, casing);
			num += 2;
		}
		return span.ToString();
	}

	private static void ToCharsBuffer(byte value, Span<char> buffer, int startingIndex = 0, Casing casing = Casing.Upper)
	{
		uint num = (uint)(((value & 0xF0) << 4) + (value & 0xF) - 35209);
		uint num2 = ((((0 - num) & 0x7070) >> 4) + num + 47545) | (uint)casing;
		buffer[startingIndex + 1] = (char)(num2 & 0xFF);
		buffer[startingIndex] = (char)(num2 >> 8);
	}
}
