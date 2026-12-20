using System;
using System.IO;
using PdfSharp.Diagnostics;
using PdfSharp.Drawing.Internal;
using PdfSharp.Pdf.Advanced;
using PdfSharp.Pdf.IO;

namespace PdfSharp.Drawing;

internal class XImage : IDisposable
{
	private bool _disposed;

	private const double FactorDPM72 = 2834.645669291339;

	private const double FactorDPM = 39.37007874015748;

	private bool _interpolate = true;

	private XImageFormat? _format;

	private XGraphics? _associatedGraphics;

	internal ImportedImage? _importedImage;

	internal string _path;

	internal Stream _stream;

	internal PdfImageTable.ImageSelector _selector;

	internal XImageState XImageState { get; set; }

	[Obsolete("Use either PixelWidth or PointWidth. Temporarily obsolete because of rearrangements for WPF. Currently same as PixelWidth, but will become PointWidth in future releases of PDFsharp.")]
	public virtual double Width
	{
		get
		{
			if (_importedImage != null)
			{
				return _importedImage.Information.Width;
			}
			return 100.0;
		}
	}

	[Obsolete("Use either PixelHeight or PointHeight. Temporarily obsolete because of rearrangements for WPF. Currently same as PixelHeight, but will become PointHeight in future releases of PDFsharp.")]
	public virtual double Height
	{
		get
		{
			if (_importedImage != null)
			{
				return _importedImage.Information.Height;
			}
			return 100.0;
		}
	}

	public virtual double PointWidth
	{
		get
		{
			if (_importedImage != null)
			{
				if (_importedImage.Information.HorizontalDPM > 0.0)
				{
					return (double)_importedImage.Information.Width * 2834.645669291339 / _importedImage.Information.HorizontalDPM;
				}
				if (_importedImage.Information.HorizontalDPI > 0.0)
				{
					return (double)(_importedImage.Information.Width * 72) / _importedImage.Information.HorizontalDPI;
				}
				return _importedImage.Information.Width;
			}
			return 100.0;
		}
	}

	public virtual double PointHeight
	{
		get
		{
			if (_importedImage != null)
			{
				if (_importedImage.Information.VerticalDPM > 0.0)
				{
					return (double)_importedImage.Information.Height * 2834.645669291339 / _importedImage.Information.VerticalDPM;
				}
				if (_importedImage.Information.VerticalDPI > 0.0)
				{
					return (double)(_importedImage.Information.Height * 72) / _importedImage.Information.VerticalDPI;
				}
				return _importedImage.Information.Height;
			}
			return 100.0;
		}
	}

	public virtual int PixelWidth
	{
		get
		{
			if (_importedImage != null)
			{
				return (int)_importedImage.Information.Width;
			}
			return 100;
		}
	}

	public virtual int PixelHeight
	{
		get
		{
			if (_importedImage != null)
			{
				return (int)_importedImage.Information.Height;
			}
			return 100;
		}
	}

	public virtual XSize Size => new XSize(PointWidth, PointHeight);

	public virtual double HorizontalResolution
	{
		get
		{
			if (_importedImage != null)
			{
				if (_importedImage.Information.HorizontalDPI > 0.0)
				{
					return _importedImage.Information.HorizontalDPI;
				}
				if (_importedImage.Information.HorizontalDPM > 0.0)
				{
					return _importedImage.Information.HorizontalDPM / 39.37007874015748;
				}
				if (_importedImage.Information.DefaultDPI > 0.0)
				{
					return _importedImage.Information.DefaultDPI;
				}
				return 96.0;
			}
			return 96.0;
		}
	}

	public virtual double VerticalResolution
	{
		get
		{
			if (_importedImage != null)
			{
				if (_importedImage.Information.VerticalDPI > 0.0)
				{
					return _importedImage.Information.VerticalDPI;
				}
				if (_importedImage.Information.VerticalDPM > 0.0)
				{
					return _importedImage.Information.VerticalDPM / 39.37007874015748;
				}
				if (_importedImage.Information.DefaultDPI > 0.0)
				{
					return _importedImage.Information.DefaultDPI;
				}
				return 96.0;
			}
			return 96.0;
		}
	}

	public virtual bool Interpolate
	{
		get
		{
			return _interpolate;
		}
		set
		{
			_interpolate = value;
		}
	}

	public XImageFormat Format => _format ?? NRT.ThrowOnNull<XImageFormat>();

	internal XGraphics? AssociatedGraphics
	{
		get
		{
			return _associatedGraphics;
		}
		set
		{
			_associatedGraphics = value;
		}
	}

	protected XImage()
	{
	}

	private XImage(ImportedImage image)
	{
		_importedImage = image ?? throw new ArgumentNullException("image");
		Initialize();
	}

	private XImage(string path)
	{
		path = Path.GetFullPath(path);
		if (!File.Exists(path))
		{
			throw new FileNotFoundException(PSSR.FileNotFound(path));
		}
		_path = path;
		Initialize();
	}

	private XImage(Stream stream)
	{
		_stream = stream;
		Initialize();
	}

	public static XImage FromFile(string path)
	{
		if (PdfReader.TestPdfFile(path) > 0)
		{
			return new XPdfForm(path);
		}
		return new XImage(ImageImporter.GetImageImporter().ImportImage(path) ?? throw new InvalidOperationException("Unsupported image format."))
		{
			_path = path
		};
	}

	public static XImage FromStream(Stream stream)
	{
		if (stream == null)
		{
			throw new ArgumentNullException("stream");
		}
		if (PdfReader.TestPdfFile(stream) > 0)
		{
			return new XPdfForm(stream);
		}
		return new XImage(ImageImporter.GetImageImporter().ImportImage(stream) ?? throw new InvalidOperationException("Unsupported image format."))
		{
			_stream = stream
		};
	}

	public static bool ExistsFile(string path)
	{
		if (PdfReader.TestPdfFile(path) > 0)
		{
			return true;
		}
		return File.Exists(path);
	}

	internal void Initialize()
	{
		if (_importedImage != null)
		{
			if (_importedImage is ImportedImageJpeg)
			{
				_format = XImageFormat.Jpeg;
			}
			else
			{
				_format = XImageFormat.Png;
			}
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (!_disposed)
		{
			_disposed = true;
		}
		_importedImage = null;
	}

	internal void AssociateWithGraphics(XGraphics gfx)
	{
		if (_associatedGraphics != null)
		{
			throw new InvalidOperationException("XImage already associated with XGraphics.");
		}
		_associatedGraphics = null;
	}

	internal void DisassociateWithGraphics()
	{
		if (_associatedGraphics == null)
		{
			throw new InvalidOperationException("No XImage is associated with XGraphics.");
		}
		_associatedGraphics.DisassociateImage();
	}

	internal void DisassociateWithGraphics(XGraphics gfx)
	{
		if (_associatedGraphics != gfx)
		{
			throw new InvalidOperationException("An XImage already associated with XGraphics.");
		}
		_associatedGraphics = gfx;
	}
}
