using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;

namespace PdfSharp.BigGustave;

internal class PngBuilder
{
	public class SaveOptions
	{
		public bool AttemptCompression { get; set; }

		public int MaxDegreeOfParallelism { get; set; } = 1;
	}

	private const byte Deflate32KbWindow = 120;

	private const byte ChecksumBits = 1;

	private readonly byte[] rawData;

	private readonly bool hasAlphaChannel;

	private readonly int width;

	private readonly int height;

	private readonly int bytesPerPixel;

	private bool hasTooManyColorsForPalette;

	private readonly int backgroundColorInt;

	private readonly Dictionary<int, int> colorCounts;

	private readonly List<(string keyword, byte[] data)> storedStrings = new List<(string, byte[])>();

	public static PngBuilder Create(int width, int height, bool hasAlphaChannel)
	{
		int num = (hasAlphaChannel ? 4 : 3);
		return new PngBuilder(new byte[height * width * num + height], hasAlphaChannel, width, height, num);
	}

	public static PngBuilder FromPng(Png png)
	{
		PngBuilder pngBuilder = Create(png.Width, png.Height, png.HasAlphaChannel);
		for (int i = 0; i < png.Height; i++)
		{
			for (int j = 0; j < png.Width; j++)
			{
				pngBuilder.SetPixel(png.GetPixel(j, i), j, i);
			}
		}
		return pngBuilder;
	}

	public static PngBuilder FromPngBytes(byte[] png)
	{
		return FromPng(Png.Open(png));
	}

	public static PngBuilder FromBgra32Pixels(byte[] data, int width, int height, bool useAlphaChannel = true)
	{
		using MemoryStream data2 = new MemoryStream(data);
		return FromBgra32Pixels(data2, width, height, useAlphaChannel);
	}

	public static PngBuilder FromBgra32Pixels(Stream data, int width, int height, bool useAlphaChannel = true)
	{
		int num = (useAlphaChannel ? 4 : 3);
		PngBuilder pngBuilder = new PngBuilder(new byte[height * width * num + height], useAlphaChannel, width, height, num);
		byte[] array = new byte[4];
		for (int i = 0; i < height; i++)
		{
			for (int j = 0; j < width; j++)
			{
				int num2 = data.Read(array, 0, array.Length);
				if (num2 != 4)
				{
					throw new InvalidOperationException($"Unexpected end of stream, expected to read 4 bytes at offset {data.Position - num2} for (x: {j}, y: {i}), instead got {num2}.");
				}
				if (useAlphaChannel)
				{
					pngBuilder.SetPixel(new Pixel(array[0], array[1], array[2], array[3], isGrayscale: false), j, i);
				}
				else
				{
					pngBuilder.SetPixel(array[0], array[1], array[2], j, i);
				}
			}
		}
		return pngBuilder;
	}

	private PngBuilder(byte[] rawData, bool hasAlphaChannel, int width, int height, int bytesPerPixel)
	{
		this.rawData = rawData;
		this.hasAlphaChannel = hasAlphaChannel;
		this.width = width;
		this.height = height;
		this.bytesPerPixel = bytesPerPixel;
		backgroundColorInt = PixelToColorInt(0, 0, 0, (byte)((!hasAlphaChannel) ? byte.MaxValue : 0));
		colorCounts = new Dictionary<int, int> { 
		{
			backgroundColorInt,
			width * height
		} };
	}

	public PngBuilder SetPixel(byte r, byte g, byte b, int x, int y)
	{
		return SetPixel(new Pixel(r, g, b), x, y);
	}

	public PngBuilder SetPixel(Pixel pixel, int x, int y)
	{
		if (!hasTooManyColorsForPalette)
		{
			int num = PixelToColorInt(pixel);
			if (num != backgroundColorInt)
			{
				if (!colorCounts.ContainsKey(num))
				{
					colorCounts[num] = 1;
				}
				else
				{
					colorCounts[num]++;
				}
				colorCounts[backgroundColorInt]--;
				if (colorCounts[backgroundColorInt] == 0)
				{
					colorCounts.Remove(backgroundColorInt);
				}
			}
			if (colorCounts.Count > 256)
			{
				hasTooManyColorsForPalette = true;
			}
		}
		int num2 = y * (width * bytesPerPixel + 1) + 1 + x * bytesPerPixel;
		rawData[num2++] = pixel.R;
		rawData[num2++] = pixel.G;
		rawData[num2++] = pixel.B;
		if (hasAlphaChannel)
		{
			rawData[num2] = pixel.A;
		}
		return this;
	}

	public PngBuilder StoreText(string keyword, string text)
	{
		if (keyword == null)
		{
			throw new ArgumentNullException("keyword", "Keyword may not be null.");
		}
		if (text == null)
		{
			throw new ArgumentNullException("text", "Text may not be null.");
		}
		if (keyword == string.Empty)
		{
			throw new ArgumentException("Keyword may not be empty.", "keyword");
		}
		if (keyword.Length > 79)
		{
			throw new ArgumentException($"Keyword must be between 1 - 79 characters, provided keyword '{keyword}' has length of {keyword.Length} characters.", "keyword");
		}
		for (int i = 0; i < keyword.Length; i++)
		{
			char c = keyword[i];
			if ((c < ' ' || c > '~') && (c < '¡' || c > 'ÿ'))
			{
				throw new ArgumentException("The keyword can only contain printable Latin 1 characters and spaces in the ranges 32 - 126 or 161 -255. " + $"The provided keyword '{keyword}' contained an invalid character ({c}) at index {i}.", "keyword");
			}
		}
		byte[] bytes = Encoding.UTF8.GetBytes(text);
		for (int j = 0; j < bytes.Length; j++)
		{
			if (bytes[j] == 0)
			{
				throw new ArgumentOutOfRangeException("text", "The provided text contained a null (0) byte when converted to UTF-8. Null bytes are not permitted. Text was: '" + text + "'");
			}
		}
		storedStrings.Add((keyword, bytes));
		return this;
	}

	public byte[] Save(SaveOptions? options = null)
	{
		using MemoryStream memoryStream = new MemoryStream();
		Save(memoryStream, options);
		return memoryStream.ToArray();
	}

	public void Save(Stream outputStream, SaveOptions? options = null)
	{
		options = options ?? new SaveOptions();
		byte[] array = null;
		int dataLength = rawData.Length;
		int num = 8;
		if (!hasTooManyColorsForPalette && !hasAlphaChannel)
		{
			List<int> list = (from x in colorCounts
				orderby x.Value descending
				select x.Key).ToList();
			num = ((list.Count > 16) ? 8 : 4);
			bool flag = ((num == 8) ? 1 : 2) == 2;
			array = new byte[3 * list.Count];
			for (int num2 = 0; num2 < list.Count; num2++)
			{
				(byte, byte, byte, byte) tuple = ColorIntToPixel(list[num2]);
				int num3 = num2 * 3;
				array[num3++] = tuple.Item1;
				array[num3++] = tuple.Item2;
				array[num3] = tuple.Item3;
			}
			int num4 = 0;
			for (int num5 = 0; num5 < height; num5++)
			{
				rawData[num4++] = 0;
				for (int num6 = 0; num6 < width; num6++)
				{
					int num7 = num5 * width * bytesPerPixel + num5 + 1 + num6 * bytesPerPixel;
					byte r = rawData[num7++];
					byte g = rawData[num7++];
					byte b = rawData[num7];
					int item = PixelToColorInt(r, g, b);
					byte b2 = (byte)list.IndexOf(item);
					if (flag)
					{
						if (num6 % 2 == 1)
						{
							rawData[num4] += b2;
							num4++;
						}
						else
						{
							rawData[num4] = (byte)(b2 << 4);
						}
					}
					else
					{
						rawData[num4++] = b2;
					}
				}
			}
			dataLength = num4;
		}
		else
		{
			AttemptCompressionOfRawData(rawData, options);
		}
		outputStream.Write(HeaderValidationResult.ExpectedHeader, 0, HeaderValidationResult.ExpectedHeader.Length);
		PngStreamWriteHelper pngStreamWriteHelper = new PngStreamWriteHelper(outputStream);
		pngStreamWriteHelper.WriteChunkLength(13);
		pngStreamWriteHelper.WriteChunkHeader(ImageHeader.HeaderBytes);
		StreamHelper.WriteBigEndianInt32(pngStreamWriteHelper, width);
		StreamHelper.WriteBigEndianInt32(pngStreamWriteHelper, height);
		pngStreamWriteHelper.WriteByte((byte)num);
		ColorType colorType = ColorType.ColorUsed;
		if (hasAlphaChannel)
		{
			colorType |= ColorType.AlphaChannelUsed;
		}
		if (array != null)
		{
			colorType |= ColorType.PaletteUsed;
		}
		pngStreamWriteHelper.WriteByte((byte)colorType);
		pngStreamWriteHelper.WriteByte(0);
		pngStreamWriteHelper.WriteByte(0);
		pngStreamWriteHelper.WriteByte(0);
		pngStreamWriteHelper.WriteCrc();
		if (array != null)
		{
			pngStreamWriteHelper.WriteChunkLength(array.Length);
			pngStreamWriteHelper.WriteChunkHeader(Encoding.ASCII.GetBytes("PLTE"));
			pngStreamWriteHelper.Write(array, 0, array.Length);
			pngStreamWriteHelper.WriteCrc();
		}
		byte[] array2 = Compress(rawData, dataLength, options);
		pngStreamWriteHelper.WriteChunkLength(array2.Length);
		pngStreamWriteHelper.WriteChunkHeader(Encoding.ASCII.GetBytes("IDAT"));
		pngStreamWriteHelper.Write(array2, 0, array2.Length);
		pngStreamWriteHelper.WriteCrc();
		foreach (var storedString in storedStrings)
		{
			byte[] bytes = Encoding.GetEncoding("iso-8859-1").GetBytes(storedString.keyword);
			int length = bytes.Length + 1 + 1 + 1 + 1 + 1 + storedString.data.Length;
			pngStreamWriteHelper.WriteChunkLength(length);
			pngStreamWriteHelper.WriteChunkHeader(Encoding.ASCII.GetBytes("iTXt"));
			pngStreamWriteHelper.Write(bytes, 0, bytes.Length);
			pngStreamWriteHelper.WriteByte(0);
			pngStreamWriteHelper.WriteByte(0);
			pngStreamWriteHelper.WriteByte(0);
			pngStreamWriteHelper.WriteByte(0);
			pngStreamWriteHelper.WriteByte(0);
			pngStreamWriteHelper.Write(storedString.data, 0, storedString.data.Length);
			pngStreamWriteHelper.WriteCrc();
		}
		pngStreamWriteHelper.WriteChunkLength(0);
		pngStreamWriteHelper.WriteChunkHeader(Encoding.ASCII.GetBytes("IEND"));
		pngStreamWriteHelper.WriteCrc();
	}

	private static byte[] Compress(byte[] data, int dataLength, SaveOptions options)
	{
		CompressionLevel compressionLevel = ((options == null || !options.AttemptCompression) ? CompressionLevel.Fastest : CompressionLevel.Optimal);
		using MemoryStream memoryStream = new MemoryStream();
		using DeflateStream deflateStream = new DeflateStream(memoryStream, compressionLevel, leaveOpen: true);
		deflateStream.Write(data, 0, dataLength);
		deflateStream.Close();
		memoryStream.Seek(0L, SeekOrigin.Begin);
		byte[] array = new byte[2 + memoryStream.Length + 4];
		array[0] = 120;
		array[1] = 1;
		int num = 0;
		int num2;
		while ((num2 = memoryStream.ReadByte()) != -1)
		{
			array[2 + num] = (byte)num2;
			num++;
		}
		int num3 = Adler32Checksum.Calculate(data, dataLength);
		long num4 = 2 + memoryStream.Length;
		array[num4++] = (byte)(num3 >> 24);
		array[num4++] = (byte)(num3 >> 16);
		array[num4++] = (byte)(num3 >> 8);
		array[num4] = (byte)num3;
		return array;
	}

	private void AttemptCompressionOfRawData(byte[] rawData, SaveOptions options)
	{
		if (!options.AttemptCompression)
		{
			return;
		}
		int num = 1 + bytesPerPixel * width;
		int num2 = rawData.Length / num;
		byte[] array = new byte[num - 1];
		for (int i = 0; i < num2; i++)
		{
			int sourceIndex = i * num + 1;
			Array.Copy(rawData, sourceIndex, array, 0, num - 1);
			int num3 = 0;
			for (int j = 0; j < array.Length; j++)
			{
				num3 += array[j];
			}
			for (int k = 0; k < array.Length; k++)
			{
			}
		}
	}

	private static int PixelToColorInt(Pixel p)
	{
		return PixelToColorInt(p.R, p.G, p.B, p.A);
	}

	private static int PixelToColorInt(byte r, byte g, byte b, byte a = byte.MaxValue)
	{
		return (a << 24) + (r << 16) + (g << 8) + b;
	}

	private static (byte r, byte g, byte b, byte a) ColorIntToPixel(int i)
	{
		return (r: (byte)(i >> 16), g: (byte)(i >> 8), b: (byte)i, a: (byte)(i >> 24));
	}
}
