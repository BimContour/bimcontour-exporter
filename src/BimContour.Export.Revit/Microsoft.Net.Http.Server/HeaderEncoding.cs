using System.Text;

namespace Microsoft.Net.Http.Server;

internal static class HeaderEncoding
{
	private static Encoding Encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: false);

	internal unsafe static string GetString(sbyte* pBytes, int byteCount)
	{
		int charCount = Encoding.GetCharCount((byte*)pBytes, byteCount);
		char[] array = new char[charCount];
		fixed (char* chars = array)
		{
			Encoding.GetChars((byte*)pBytes, byteCount, chars, charCount);
		}
		return new string(array);
	}

	internal static byte[] GetBytes(string myString)
	{
		return Encoding.GetBytes(myString);
	}
}
