using System;
using System.Text;

namespace PdfSharp.Drawing.Internal;

internal class ImageImporterJpeg : ImageImporterRoot, IImageImporter
{
	public ImportedImage? ImportImage(StreamReaderHelper stream)
	{
		try
		{
			stream.CurrentOffset = 0;
			if (TestFileHeader(stream))
			{
				stream.CurrentOffset += 2;
				ImagePrivateDataDct data = new ImagePrivateDataDct(stream.Data, stream.Length);
				ImportedImageJpeg importedImageJpeg = new ImportedImageJpeg(this, data);
				importedImageJpeg.Information.DefaultDPI = 72.0;
				if (TestJfifHeader(stream, importedImageJpeg))
				{
					bool flag = false;
					bool flag2 = false;
					while (MoveToNextHeader(stream))
					{
						if (TestColorFormatHeader(stream, importedImageJpeg))
						{
							flag = true;
						}
						else if (TestInfoHeader(stream, importedImageJpeg))
						{
							flag2 = true;
						}
					}
					if (flag & flag2)
					{
						return importedImageJpeg;
					}
				}
			}
		}
		catch (Exception)
		{
		}
		return null;
	}

	private bool TestFileHeader(StreamReaderHelper stream)
	{
		return stream.GetWord(0, bigEndian: true) == 65496;
	}

	private bool TestJfifHeader(StreamReaderHelper stream, ImportedImage ii)
	{
		if (!TestJfifHeaderWorker(stream, ii) && !TestExifHeaderWorker(stream) && !TestApp2HeaderWorker(stream))
		{
			return TestApp13HeaderWorker(stream);
		}
		return true;
	}

	private bool TestJfifHeaderWorker(StreamReaderHelper stream, ImportedImage ii)
	{
		if (stream.GetWord(0, bigEndian: true) == 65504 && stream.GetDWord(4, bigEndian: true) == 1246120262 && stream.GetWord(2, bigEndian: true) >= 16)
		{
			stream.GetWord(9, bigEndian: true);
			int num = stream.GetByte(11);
			int word = stream.GetWord(12, bigEndian: true);
			int word2 = stream.GetWord(14, bigEndian: true);
			switch (num)
			{
			case 0:
				ii.Information.HorizontalAspectRatio = word;
				ii.Information.VerticalAspectRatio = word2;
				break;
			case 1:
				ii.Information.HorizontalDPI = word;
				ii.Information.VerticalDPI = word2;
				break;
			case 2:
				ii.Information.HorizontalDPM = word * 100;
				ii.Information.VerticalDPM = word2 * 100;
				break;
			}
			return true;
		}
		return false;
	}

	private bool TestExifHeaderWorker(StreamReaderHelper stream)
	{
		if (stream.GetWord(0, bigEndian: true) == 65505 && stream.GetDWord(4, bigEndian: true) == 1165519206)
		{
			ushort word = stream.GetWord(8, bigEndian: true);
			int word2 = stream.GetWord(10, bigEndian: true);
			if (word == 0 && (word2 == 19789 || word2 == 18761))
			{
				return true;
			}
		}
		return false;
	}

	private bool TestApp2HeaderWorker(StreamReaderHelper stream)
	{
		if (stream.GetWord(0, bigEndian: true) == 65506)
		{
			int word = stream.GetWord(2, bigEndian: true);
			StringBuilder stringBuilder = new StringBuilder();
			int num = 4;
			do
			{
				byte b = stream.GetByte(num);
				if (b == 0)
				{
					break;
				}
				stringBuilder.Append((char)b);
				num++;
			}
			while (num < word);
			if (!stringBuilder.ToString().Equals("ICC_PROFILE"))
			{
				return false;
			}
			return true;
		}
		return false;
	}

	private bool TestApp13HeaderWorker(StreamReaderHelper stream)
	{
		if (stream.GetWord(0, bigEndian: true) == 65517)
		{
			int word = stream.GetWord(2, bigEndian: true);
			StringBuilder stringBuilder = new StringBuilder();
			int num = 4;
			do
			{
				byte b = stream.GetByte(num);
				if (b == 0)
				{
					break;
				}
				stringBuilder.Append((char)b);
				num++;
			}
			while (num < word);
			string text = stringBuilder.ToString();
			if (!text.StartsWith("Photoshop ") && !text.StartsWith("Adobe_Photoshop"))
			{
				return false;
			}
			num++;
			if (num + 3 < word && stream.GetDWord(num, bigEndian: true) == 943868237)
			{
				return true;
			}
		}
		return false;
	}

	private bool TestColorFormatHeader(StreamReaderHelper stream, ImportedImage ii)
	{
		if (stream.GetWord(0, bigEndian: true) == 65498)
		{
			int num = stream.GetByte(4);
			if (num < 1 || num > 4 || num == 2)
			{
				return false;
			}
			if (stream.GetWord(2, bigEndian: true) != 6 + 2 * num)
			{
				return false;
			}
			ii.Information.ImageFormat = num switch
			{
				1 => ImageInformation.ImageFormats.JPEGGRAY, 
				3 => ImageInformation.ImageFormats.JPEG, 
				_ => ImageInformation.ImageFormats.JPEGRGBW, 
			};
			return true;
		}
		return false;
	}

	private bool TestInfoHeader(StreamReaderHelper stream, ImportedImage ii)
	{
		int word = stream.GetWord(0, bigEndian: true);
		if ((word >= 65472 && word <= 65475) || (word >= 65481 && word <= 65483))
		{
			int word2 = stream.GetWord(5, bigEndian: true);
			int word3 = stream.GetWord(7, bigEndian: true);
			ii.Information.Width = (uint)word3;
			ii.Information.Height = (uint)word2;
			return true;
		}
		return false;
	}

	private bool MoveToNextHeader(StreamReaderHelper stream)
	{
		int word = stream.GetWord(2, bigEndian: true);
		byte b = stream.GetByte(0);
		int num = stream.GetByte(1);
		if (b == byte.MaxValue)
		{
			switch (num)
			{
			case 217:
				return false;
			case 1:
			case 208:
			case 209:
			case 210:
			case 211:
			case 212:
			case 213:
			case 214:
			case 215:
				stream.CurrentOffset += 2;
				return true;
			default:
				stream.CurrentOffset += 2 + word;
				return true;
			}
		}
		return false;
	}

	public ImageData PrepareImage(ImagePrivateData data)
	{
		throw new NotImplementedException();
	}
}
