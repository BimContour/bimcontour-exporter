using System;
using PdfSharp.Pdf.IO;

namespace PdfSharp.Pdf.Filters;

internal static class PngFilter
{
	internal static void Unfilter(int stride, int bpp, byte[] inData, byte[] outData)
	{
		byte[] array = new byte[stride];
		byte[] array2 = new byte[stride];
		int i = 0;
		int num = 0;
		for (; i < inData.Length; i += stride + 1)
		{
			Array.Copy(inData, i + 1, array2, 0, stride);
			byte b = inData[i];
			if (b > 4)
			{
				throw new PdfReaderException($"Unexpected Png-Predictor {b} in Xref Stream. Expected 0 to 4.");
			}
			switch (b)
			{
			case 0:
			{
				for (int k = 0; k < array2.Length; k++)
				{
					outData[num++] = array2[k];
				}
				break;
			}
			case 1:
			{
				for (int m = 0; m < array2.Length; m++)
				{
					int num3 = ((m >= bpp) ? outData[num - bpp] : 0);
					outData[num++] = (byte)(array2[m] + num3);
				}
				break;
			}
			case 2:
			{
				for (int n = 0; n < array2.Length; n++)
				{
					outData[num++] = (byte)(array2[n] + array[n]);
				}
				break;
			}
			case 3:
			{
				for (int l = 0; l < array2.Length; l++)
				{
					int num2 = ((l >= bpp) ? outData[num - bpp] : 0);
					outData[num++] = (byte)(array2[l] + (byte)((num2 + array[l]) / 2));
				}
				break;
			}
			case 4:
			{
				for (int j = 0; j < array2.Length; j++)
				{
					byte a = (byte)((j >= bpp) ? outData[num - bpp] : 0);
					byte b2 = array[j];
					byte c = (byte)((j >= bpp) ? array[j - bpp] : 0);
					outData[num++] = (byte)(array2[j] + PaethPredictor(a, b2, c));
				}
				break;
			}
			}
			Array.Copy(outData, num - stride, array, 0, stride);
		}
	}

	private static byte PaethPredictor(byte a, byte b, byte c)
	{
		int num = a + b - c;
		int num2 = Math.Abs(num - a);
		int num3 = Math.Abs(num - b);
		int num4 = Math.Abs(num - c);
		if (num2 <= num3 && num2 <= num4)
		{
			return a;
		}
		if (num3 <= num4)
		{
			return b;
		}
		return c;
	}
}
