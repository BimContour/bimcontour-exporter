using System;
using System.Collections.Generic;
using System.IO;

namespace PdfSharp.Drawing.Internal;

internal class ImageImporter
{
	private readonly List<IImageImporter> _importers = new List<IImageImporter>();

	public static ImageImporter GetImageImporter()
	{
		return new ImageImporter();
	}

	private ImageImporter()
	{
		_importers.Add(new ImageImporterJpeg());
		_importers.Add(new ImageImporterBmp());
		_importers.Add(new ImageImporterPng());
	}

	public ImportedImage? ImportImage(Stream stream)
	{
		long num = -1L;
		try
		{
			num = stream.Length;
		}
		catch (Exception)
		{
		}
		if (num < -1 || num > int.MaxValue)
		{
			throw new InvalidOperationException($"Image files with a size of {num} bytes are not supported. Use image files smaller than 2 GiB.");
		}
		using StreamReaderHelper helper = new StreamReaderHelper(stream, (int)num);
		return TryImageImport(helper);
	}

	public ImportedImage? ImportImage(string filename)
	{
		using StreamReaderHelper helper = new StreamReaderHelper(File.ReadAllBytes(filename));
		return TryImageImport(helper);
	}

	private ImportedImage? TryImageImport(StreamReaderHelper helper)
	{
		foreach (IImageImporter importer in _importers)
		{
			helper.Reset();
			ImportedImage importedImage = importer.ImportImage(helper);
			if (importedImage != null)
			{
				return importedImage;
			}
		}
		return null;
	}
}
