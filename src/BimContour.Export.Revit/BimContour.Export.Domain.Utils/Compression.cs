using System.IO;
using System.Text;
using LZMA;

namespace BimContour.Export.Domain.Utils;

public class Compression
{
	public static byte[] CompressString(string text)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(text);
		return CompressBytes(bytes);
	}

	public static byte[] CompressBytes(byte[] bytes)
	{
		byte[] buffer = Engine.Compress(bytes);
		return new MemoryStream(buffer).ToArray();
	}
}
