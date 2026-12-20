using System;
using System.Security.Cryptography;
using System.Text;
using IdentityModel.Internal;

namespace IdentityModel;

internal static class StringExtensions
{
	public static string ToSha256(this string input)
	{
		if (input.IsMissing())
		{
			return string.Empty;
		}
		using SHA256 sHA = SHA256.Create();
		byte[] bytes = Encoding.UTF8.GetBytes(input);
		return Convert.ToBase64String(sHA.ComputeHash(bytes));
	}

	public static string ToSha512(this string input)
	{
		if (input.IsMissing())
		{
			return string.Empty;
		}
		using SHA512 sHA = SHA512.Create();
		byte[] bytes = Encoding.UTF8.GetBytes(input);
		return Convert.ToBase64String(sHA.ComputeHash(bytes));
	}
}
