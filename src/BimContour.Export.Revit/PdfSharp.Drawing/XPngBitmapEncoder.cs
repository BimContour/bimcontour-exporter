using System;
using System.IO;

namespace PdfSharp.Drawing;

internal sealed class XPngBitmapEncoder : XBitmapEncoder
{
	internal XPngBitmapEncoder()
	{
	}

	public override void Save(Stream stream)
	{
		if (Source == null)
		{
			throw new InvalidOperationException("No image source.");
		}
	}
}
