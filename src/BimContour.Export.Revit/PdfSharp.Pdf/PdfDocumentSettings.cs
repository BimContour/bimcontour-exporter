using PdfSharp.Drawing;

namespace PdfSharp.Pdf;

internal sealed class PdfDocumentSettings
{
	private TrimMargins _trimMargins = new TrimMargins();

	public TrimMargins TrimMargins
	{
		get
		{
			if (_trimMargins == null)
			{
				_trimMargins = new TrimMargins();
			}
			return _trimMargins;
		}
		set
		{
			if (_trimMargins == null)
			{
				_trimMargins = new TrimMargins();
			}
			if (value != null)
			{
				_trimMargins.Left = value.Left;
				_trimMargins.Right = value.Right;
				_trimMargins.Top = value.Top;
				_trimMargins.Bottom = value.Bottom;
			}
			else
			{
				_trimMargins.All = XUnit.Zero;
			}
		}
	}

	internal PdfDocumentSettings(PdfDocument document)
	{
	}
}
