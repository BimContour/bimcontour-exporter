using System.Text;

namespace Volo.Abp.Text;

internal class StringHelper
{
	public static string? ConvertFromBytesWithoutBom(byte[]? bytes, Encoding? encoding = null)
	{
		if (bytes == null)
		{
			return null;
		}
		if (encoding == null)
		{
			encoding = Encoding.UTF8;
		}
		if (bytes.Length >= 3 && bytes[0] == 239 && bytes[1] == 187 && bytes[2] == 191)
		{
			return encoding.GetString(bytes, 3, bytes.Length - 3);
		}
		return encoding.GetString(bytes);
	}
}
