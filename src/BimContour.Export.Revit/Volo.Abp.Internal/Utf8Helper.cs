using System.IO;
using System.Text;

namespace Volo.Abp.Internal;

internal static class Utf8Helper
{
	public static string ReadStringFromStream(Stream stream)
	{
		byte[] allBytes = stream.GetAllBytes();
		int num = (HasBom(allBytes) ? 3 : 0);
		return Encoding.UTF8.GetString(allBytes, num, allBytes.Length - num);
	}

	private static bool HasBom(byte[] bytes)
	{
		if (bytes.Length < 3)
		{
			return false;
		}
		if (bytes[0] != 239 || bytes[1] != 187 || bytes[2] != 191)
		{
			return false;
		}
		return true;
	}
}
