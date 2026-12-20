using System;
using System.IO;
using PdfSharp.BigGustave;

namespace PdfSharp.Drawing.Internal;

internal class ImageImporterPng : ImageImporterRoot, IImageImporter
{
	private class MyVisitor : IChunkVisitor
	{
		internal bool IsValid;

		internal bool IsMeter;

		internal int Vertical;

		internal int Horizontal;

		public void Visit(Stream stream, ImageHeader header, ChunkHeader chunkHeader, byte[] data, byte[] crc)
		{
			if (chunkHeader.Name == "pHYs" && data.Length >= 9)
			{
				IsMeter = data[8] == 1;
				Horizontal = data[3] + data[2] * 256 + data[1] * 65536 + data[0] * 16777216;
				Vertical = data[7] + data[6] * 256 + data[5] * 65536 + data[4] * 16777216;
				IsValid = true;
			}
		}
	}

	public ImportedImage? ImportImage(StreamReaderHelper stream)
	{
		try
		{
			stream.CurrentOffset = 0;
			if (TestPngFileHeader(stream))
			{
				ImportedImage importedImage = new ImportedImagePng(this);
				if (TestPngInfoHeader(stream, importedImage))
				{
					return importedImage;
				}
			}
		}
		catch (Exception)
		{
		}
		return null;
	}

	private bool TestPngFileHeader(StreamReaderHelper stream)
	{
		byte[] array = new byte[16]
		{
			137, 80, 78, 71, 13, 10, 26, 10, 0, 0,
			0, 13, 73, 72, 68, 82
		};
		int num = 0;
		byte[] array2 = array;
		foreach (byte b in array2)
		{
			if (stream.GetByte(num) != b)
			{
				return false;
			}
			num++;
		}
		return true;
	}

	private bool TestPngInfoHeader(StreamReaderHelper stream, ImportedImage ii)
	{
		stream.CurrentOffset = 16;
		uint dWord = stream.GetDWord(0, bigEndian: true);
		uint dWord2 = stream.GetDWord(4, bigEndian: true);
		byte b = stream.GetByte(8);
		byte b2 = stream.GetByte(9);
		stream.GetByte(10);
		stream.GetByte(11);
		stream.GetByte(12);
		ii.Information.Width = dWord;
		ii.Information.Height = dWord2;
		ii.Information.HorizontalDPI = 0.0;
		ii.Information.VerticalDPI = 0.0;
		ii.Information.HorizontalDPM = 0.0;
		ii.Information.VerticalDPM = 0.0;
		ii.Information.HorizontalAspectRatio = 0.0;
		ii.Information.VerticalAspectRatio = 0.0;
		ii.Information.DefaultDPI = 96.0;
		ii.Information.ColorsUsed = 0u;
		switch (b2)
		{
		case 0:
			if (b == 8)
			{
				ii.Information.ImageFormat = ImageInformation.ImageFormats.Grayscale8;
				break;
			}
			throw new Exception($"Unsupported bit depth {b} for PNG color type {b2}.");
		case 2:
			if (b == 8)
			{
				ii.Information.ImageFormat = ImageInformation.ImageFormats.RGB24;
				break;
			}
			throw new Exception($"Unsupported bit depth {b} for PNG color type {b2}.");
		case 3:
			switch (b)
			{
			case 1:
				ii.Information.ImageFormat = ImageInformation.ImageFormats.Palette1;
				break;
			case 4:
				ii.Information.ImageFormat = ImageInformation.ImageFormats.Palette4;
				break;
			case 8:
				ii.Information.ImageFormat = ImageInformation.ImageFormats.Palette8;
				break;
			default:
				throw new Exception($"Unsupported bit depth {b} for PNG color type {b2}.");
			}
			break;
		case 4:
			if (b == 8)
			{
				ii.Information.ImageFormat = ImageInformation.ImageFormats.Grayscale8;
				break;
			}
			throw new Exception($"Unsupported bit depth {b} for PNG color type {b2}.");
		case 6:
			if (b == 8)
			{
				ii.Information.ImageFormat = ImageInformation.ImageFormats.ARGB32;
				break;
			}
			throw new Exception($"Unsupported bit depth {b} for PNG color type {b2}.");
		default:
			throw new Exception($"Unsupported PNG color type {b2}.");
		}
		if (stream.OriginalStream != null)
		{
			stream.OriginalStream.Position = 0L;
		}
		MyVisitor myVisitor = new MyVisitor();
		Png png = ((stream.OriginalStream != null) ? Png.Open(stream.OriginalStream, myVisitor) : Png.Open(stream.Data, myVisitor));
		if (png.Width != ii.Information.Width || png.Height != ii.Information.Height)
		{
			throw new Exception("Unsupported PNG image - internal error.");
		}
		if (myVisitor.IsValid)
		{
			if (myVisitor.IsMeter)
			{
				ii.Information.HorizontalDPM = myVisitor.Horizontal;
				ii.Information.VerticalDPM = myVisitor.Vertical;
			}
			ii.Information.HorizontalAspectRatio = myVisitor.Horizontal;
			ii.Information.VerticalAspectRatio = myVisitor.Vertical;
		}
		switch (ii.Information.ImageFormat)
		{
		case ImageInformation.ImageFormats.RGB24:
		case ImageInformation.ImageFormats.ARGB32:
		{
			if (!png.HasAlphaChannel && ii.Information.ImageFormat == ImageInformation.ImageFormats.ARGB32)
			{
				throw new Exception("Unsupported PNG ARGB32 image - internal error.");
			}
			if (png.HasAlphaChannel && ii.Information.ImageFormat == ImageInformation.ImageFormats.RGB24)
			{
				throw new Exception("Unsupported PNG RGB24 image - internal error.");
			}
			bool flag5 = ii.Information.ImageFormat == ImageInformation.ImageFormats.ARGB32;
			int num21 = png.Width * 3 * png.Height;
			int num22 = png.Width * png.Height;
			byte[] array12 = new byte[num21];
			byte[] array13 = (flag5 ? new byte[num22] : null);
			ImagePrivateDataPng imagePrivateDataPng5 = (ImagePrivateDataPng)(ii.Data = new ImagePrivateDataPng(array12, array13));
			ii.Data.Image = ii;
			int num23 = 0;
			int num24 = 0;
			bool flag6 = false;
			for (int num25 = 0; num25 < png.Height; num25++)
			{
				for (int num26 = 0; num26 < png.Width; num26++)
				{
					Pixel pixel5 = png.GetPixel(num26, num25);
					array12[num23] = pixel5.R;
					array12[num23 + 1] = pixel5.G;
					array12[num23 + 2] = pixel5.B;
					num23 += 3;
					if (flag5)
					{
						array13[num24++] = pixel5.A;
						flag6 |= pixel5.A != byte.MaxValue;
					}
				}
			}
			if (!flag6)
			{
				imagePrivateDataPng5.AlphaMask = null;
			}
			break;
		}
		case ImageInformation.ImageFormats.Palette1:
		{
			bool hasAlphaChannel4 = png.HasAlphaChannel;
			Palette palette3 = png.GetPalette();
			if (palette3.HasAlphaValues != hasAlphaChannel4)
			{
				throw new Exception("Unsupported PNG Palette4 image - internal error.");
			}
			byte[] array9 = new byte[(png.Width + 1) / 2 * png.Height];
			byte[] array10 = (hasAlphaChannel4 ? new byte[png.Width * png.Height] : null);
			ImagePrivateDataPng imagePrivateDataPng4 = (ImagePrivateDataPng)(ii.Data = new ImagePrivateDataPng(array9, array10));
			ii.Data.Image = ii;
			uint num12 = (uint)palette3.Data.Length / 4u;
			ii.Information.ColorsUsed = num12;
			imagePrivateDataPng4.PaletteData = new byte[num12 * 3];
			byte[] array11 = (hasAlphaChannel4 ? new byte[num12] : null);
			int num13 = 0;
			for (int num14 = 0; num14 < num12; num14++)
			{
				Pixel pixel4 = palette3.GetPixel(num14);
				imagePrivateDataPng4.PaletteData[num13++] = pixel4.R;
				imagePrivateDataPng4.PaletteData[num13++] = pixel4.G;
				imagePrivateDataPng4.PaletteData[num13++] = pixel4.B;
				if (array11 != null)
				{
					array11[num14] = pixel4.A;
				}
			}
			bool flag4 = false;
			num13 = 0;
			int num15 = 0;
			int num16 = (png.Width + 7) / 8;
			for (int num17 = 0; num17 < png.Height; num17++)
			{
				for (int num18 = 0; num18 < num16; num18++)
				{
					int num19 = 0;
					for (int num20 = 0; num20 < 8; num20++)
					{
						int pixelIndex3 = png.GetPixelIndex(num18 * 8 + num20, num17);
						num19 |= pixelIndex3 << 7 - num20;
						if (hasAlphaChannel4)
						{
							array10[num15] = array11[pixelIndex3];
							flag4 |= array10[num15] != byte.MaxValue;
							num15++;
						}
					}
					array9[num13] = (byte)num19;
					num13++;
				}
			}
			if (!flag4)
			{
				imagePrivateDataPng4.AlphaMask = null;
			}
			break;
		}
		case ImageInformation.ImageFormats.Palette4:
		{
			bool hasAlphaChannel2 = png.HasAlphaChannel;
			Palette palette = png.GetPalette();
			if (palette.HasAlphaValues != hasAlphaChannel2)
			{
				throw new Exception("Unsupported PNG Palette4 image - internal error.");
			}
			byte[] array3 = new byte[(png.Width + 1) / 2 * png.Height];
			byte[] array4 = (hasAlphaChannel2 ? new byte[png.Width * png.Height] : null);
			ImagePrivateDataPng imagePrivateDataPng2 = (ImagePrivateDataPng)(ii.Data = new ImagePrivateDataPng(array3, array4));
			ii.Data.Image = ii;
			uint num3 = (uint)palette.Data.Length / 4u;
			ii.Information.ColorsUsed = num3;
			imagePrivateDataPng2.PaletteData = new byte[num3 * 3];
			byte[] array5 = (hasAlphaChannel2 ? new byte[num3] : null);
			int num4 = 0;
			for (int k = 0; k < num3; k++)
			{
				Pixel pixel2 = palette.GetPixel(k);
				imagePrivateDataPng2.PaletteData[num4++] = pixel2.R;
				imagePrivateDataPng2.PaletteData[num4++] = pixel2.G;
				imagePrivateDataPng2.PaletteData[num4++] = pixel2.B;
				if (array5 != null)
				{
					array5[k] = pixel2.A;
				}
			}
			bool flag2 = false;
			num4 = 0;
			int num5 = 0;
			for (int l = 0; l < png.Height; l++)
			{
				for (int m = 0; m < png.Width; m += 2)
				{
					int pixelIndex = png.GetPixelIndex(m, l);
					int num6 = ((m + 1 < png.Width) ? png.GetPixelIndex(m + 1, l) : 0);
					array3[num4] = (byte)(num6 + (pixelIndex << 4));
					if (hasAlphaChannel2)
					{
						array4[num5] = array5[pixelIndex];
						flag2 |= array4[num5] != byte.MaxValue;
						if (m + 1 < png.Width)
						{
							array4[num5] = array5[num6];
							flag2 |= array4[num5] != byte.MaxValue;
						}
					}
					num4++;
				}
			}
			if (!flag2)
			{
				imagePrivateDataPng2.AlphaMask = null;
			}
			break;
		}
		case ImageInformation.ImageFormats.Palette8:
		{
			bool hasAlphaChannel3 = png.HasAlphaChannel;
			Palette palette2 = png.GetPalette();
			if (palette2.HasAlphaValues != hasAlphaChannel3)
			{
				throw new Exception("Unsupported PNG Palette8 image - internal error.");
			}
			int num7 = png.Width * png.Height;
			byte[] array6 = new byte[num7];
			byte[] array7 = (hasAlphaChannel3 ? new byte[num7] : null);
			ImagePrivateDataPng imagePrivateDataPng3 = (ImagePrivateDataPng)(ii.Data = new ImagePrivateDataPng(array6, array7));
			ii.Data.Image = ii;
			uint num8 = (uint)palette2.Data.Length / 4u;
			ii.Information.ColorsUsed = num8;
			imagePrivateDataPng3.PaletteData = new byte[num8 * 3];
			byte[] array8 = (hasAlphaChannel3 ? new byte[num8] : null);
			int num9 = 0;
			for (int n = 0; n < num8; n++)
			{
				Pixel pixel3 = palette2.GetPixel(n);
				imagePrivateDataPng3.PaletteData[num9++] = pixel3.R;
				imagePrivateDataPng3.PaletteData[num9++] = pixel3.G;
				imagePrivateDataPng3.PaletteData[num9++] = pixel3.B;
				if (array8 != null)
				{
					array8[n] = pixel3.A;
				}
			}
			bool flag3 = false;
			num9 = 0;
			for (int num10 = 0; num10 < png.Height; num10++)
			{
				for (int num11 = 0; num11 < png.Width; num11++)
				{
					int pixelIndex2 = png.GetPixelIndex(num11, num10);
					array6[num9] = (byte)pixelIndex2;
					if (hasAlphaChannel3)
					{
						array7[num9] = array8[pixelIndex2];
						flag3 |= array7[num9] != byte.MaxValue;
					}
					num9++;
				}
			}
			if (!flag3)
			{
				imagePrivateDataPng3.AlphaMask = null;
			}
			break;
		}
		case ImageInformation.ImageFormats.Grayscale8:
		{
			bool hasAlphaChannel = png.HasAlphaChannel;
			int num = png.Width * png.Height;
			byte[] array = new byte[num];
			byte[] array2 = (hasAlphaChannel ? new byte[num] : null);
			ImagePrivateDataPng imagePrivateDataPng = (ImagePrivateDataPng)(ii.Data = new ImagePrivateDataPng(array, array2));
			ii.Data.Image = ii;
			bool flag = false;
			int num2 = 0;
			for (int i = 0; i < png.Height; i++)
			{
				for (int j = 0; j < png.Width; j++)
				{
					Pixel pixel = png.GetPixel(j, i);
					array[num2] = pixel.R;
					if (hasAlphaChannel)
					{
						array2[num2] = pixel.A;
						flag |= array2[num2] != byte.MaxValue;
					}
					num2++;
				}
			}
			if (!flag)
			{
				imagePrivateDataPng.AlphaMask = null;
			}
			break;
		}
		default:
			throw new Exception($"Unsupported PNG format {ii.Information.ImageFormat}.");
		}
		return true;
	}

	public ImageData PrepareImage(ImagePrivateData data)
	{
		throw new NotImplementedException();
	}
}
