using System;
using System.IO;
using PdfSharp.Internal;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;

namespace PdfSharp.Drawing;

internal class XPdfForm : XForm
{
	private bool _disposed;

	private XImage? _placeHolder;

	private int _pageCount = -1;

	private int _pageNumber = 1;

	private PdfDocument? _externalDocument;

	public XImage? PlaceHolder
	{
		get
		{
			return _placeHolder;
		}
		set
		{
			_placeHolder = value;
		}
	}

	public PdfPage? Page
	{
		get
		{
			if (IsTemplate)
			{
				return null;
			}
			return ExternalDocument.Pages[_pageNumber - 1];
		}
	}

	public int PageCount
	{
		get
		{
			if (IsTemplate)
			{
				return 1;
			}
			if (_pageCount == -1)
			{
				_pageCount = ExternalDocument.Pages.Count;
			}
			return _pageCount;
		}
	}

	public override double PointWidth => ExternalDocument.Pages[_pageNumber - 1].Width.Point;

	public override double PointHeight => ExternalDocument.Pages[_pageNumber - 1].Height.Point;

	public override int PixelWidth => DoubleUtil.DoubleToInt(PointWidth);

	public override int PixelHeight => DoubleUtil.DoubleToInt(PointHeight);

	public override XSize Size
	{
		get
		{
			PdfPage pdfPage = ExternalDocument.Pages[_pageNumber - 1];
			return new XSize(pdfPage.Width.Point, pdfPage.Height.Point);
		}
	}

	public override XMatrix Transform
	{
		get
		{
			return _transform;
		}
		set
		{
			if (_transform != value)
			{
				_pdfForm = null;
				_transform = value;
			}
		}
	}

	public int PageNumber
	{
		get
		{
			return _pageNumber;
		}
		set
		{
			if (IsTemplate)
			{
				throw new InvalidOperationException("The page number of an XPdfForm template cannot be modified.");
			}
			if (_pageNumber != value)
			{
				_pageNumber = value;
				_pdfForm = null;
			}
		}
	}

	public int PageIndex
	{
		get
		{
			return PageNumber - 1;
		}
		set
		{
			PageNumber = value + 1;
		}
	}

	internal PdfDocument ExternalDocument
	{
		get
		{
			if (IsTemplate)
			{
				throw new InvalidOperationException("This XPdfForm is a template and not an imported PDF page; therefore it has no external document.");
			}
			return _externalDocument ?? (_externalDocument = PdfDocument.Tls.GetDocument(_path));
		}
	}

	internal XPdfForm(string path)
	{
		path = ExtractPageNumber(path, out var pageNumber);
		path = Path.GetFullPath(path);
		if (!File.Exists(path))
		{
			throw new FileNotFoundException(PSSR.FileNotFound(path));
		}
		if (PdfReader.TestPdfFile(path) == 0)
		{
			throw new ArgumentException("The specified file has no valid PDF file header.", "path");
		}
		_path = path;
		if (pageNumber != 0)
		{
			PageNumber = pageNumber;
		}
	}

	internal XPdfForm(Stream stream)
	{
		_path = "*" + Guid.NewGuid().ToString("B");
		if (PdfReader.TestPdfFile(stream) == 0)
		{
			throw new ArgumentException("The specified stream has no valid PDF file header.", "stream");
		}
		_externalDocument = PdfReader.Open(stream);
	}

	public new static XPdfForm FromFile(string path)
	{
		return new XPdfForm(path);
	}

	public new static XPdfForm FromStream(Stream stream)
	{
		return new XPdfForm(stream);
	}

	internal override void Finish()
	{
		if (_formState != FormState.NotATemplate && _formState != FormState.Finished)
		{
			base.Finish();
		}
	}

	protected override void Dispose(bool disposing)
	{
		if (_disposed)
		{
			return;
		}
		_disposed = true;
		try
		{
			if (_externalDocument != null)
			{
				PdfDocument.Tls.DetachDocument(_externalDocument.Handle);
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	public static string ExtractPageNumber(string path, out int pageNumber)
	{
		if (path == null)
		{
			throw new ArgumentNullException("path");
		}
		pageNumber = 0;
		int length = path.Length;
		if (length != 0)
		{
			length--;
			if (char.IsDigit(path, length))
			{
				while (char.IsDigit(path, length) && length >= 0)
				{
					length--;
				}
				if (length > 0 && path[length] == '#' && path.IndexOf(".", StringComparison.Ordinal) != -1)
				{
					pageNumber = int.Parse(path.Substring(length + 1));
					path = path.Substring(0, length);
				}
			}
		}
		return path;
	}
}
