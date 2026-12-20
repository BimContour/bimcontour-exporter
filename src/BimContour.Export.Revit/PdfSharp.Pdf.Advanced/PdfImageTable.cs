using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using PdfSharp.Drawing;
using PdfSharp.Drawing.Internal;

namespace PdfSharp.Pdf.Advanced;

internal sealed class PdfImageTable(PdfDocument document) : PdfResourceTable(document)
{
	public class ImageSelector
	{
		public string Path { get; }

		public ImageSelector(XImage image, PdfDocumentOptions options)
		{
			if (image._path == null || image._importedImage != null)
			{
				if (image._importedImage != null)
				{
					ImageData imageData = image._importedImage.ImageData(options);
					if (imageData is ImageDataDct imageDataDct)
					{
						byte[] hash = MD5.Create().ComputeHash(imageDataDct.Data, 0, imageDataDct.Length);
						image._path = "*md5:" + HashToString(hash);
					}
					else if (imageData is ImageDataBitmap imageDataBitmap)
					{
						byte[] hash2 = MD5.Create().ComputeHash(imageDataBitmap.Data, 0, imageDataBitmap.Length);
						image._path = "*md5:" + HashToString(hash2);
					}
					else
					{
						image._path = "*" + Guid.NewGuid().ToString("B");
					}
				}
				else if (image._stream != null)
				{
					if (image._stream is MemoryStream memoryStream)
					{
						MD5 mD = MD5.Create();
						memoryStream.Position = 0L;
						byte[] hash3 = mD.ComputeHash(memoryStream);
						image._path = "*md5:" + HashToString(hash3);
					}
					else
					{
						image._path = "*" + Guid.NewGuid().ToString("B");
					}
				}
				else
				{
					image._path = "*" + Guid.NewGuid().ToString("B");
				}
			}
			if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
			{
				Path = image._path.ToLowerInvariant() + "|" + image.Interpolate;
			}
			else
			{
				Path = image._path + "|" + image.Interpolate;
			}
		}

		private string HashToString(byte[] hash)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < hash.Length; i++)
			{
				stringBuilder.Append(hash[i].ToString("X2"));
			}
			return stringBuilder.ToString();
		}

		public override bool Equals(object? obj)
		{
			if (!(obj is ImageSelector imageSelector))
			{
				return false;
			}
			return Path == imageSelector.Path;
		}

		public override int GetHashCode()
		{
			return Path.GetHashCode();
		}
	}

	private readonly Dictionary<ImageSelector, PdfImage> _images = new Dictionary<ImageSelector, PdfImage>();

	public PdfImage GetImage(XImage image)
	{
		ImageSelector imageSelector = image._selector;
		if (imageSelector == null)
		{
			imageSelector = (image._selector = new ImageSelector(image, Owner.Options));
		}
		if (!_images.TryGetValue(imageSelector, out PdfImage value))
		{
			value = new PdfImage(Owner, image);
			_images[imageSelector] = value;
		}
		return value;
	}
}
