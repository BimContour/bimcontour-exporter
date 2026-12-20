using System;
using System.IO;
using PdfSharp.Drawing;
using PdfSharp.Pdf;

namespace PdfSharp.Quality;

internal abstract class FeatureAndSnippetBase
{
	protected enum BoxOptions
	{
		None,
		Box,
		DrawX,
		Fill,
		Tile
	}

	public const double WidthInPoint = 360.0;

	public const double HeightInPoint = 480.0;

	public const double WidthInMillimeter = 127.0;

	public const double HeightInMillimeter = 169.33333333333334;

	public const double WidthInPU = 480.0;

	public const double HeightInPU = 640.0;

	public const double BoxWidth = 224.0;

	public const double BoxHeight = 144.0;

	private PdfDocument? _document;

	private PdfPage? _page;

	private XGraphics? _xgfx;

	private byte[] _pdfBytes = Array.Empty<byte>();

	private byte[] _pngBytes = Array.Empty<byte>();

	private byte[] _comparisonBytes = Array.Empty<byte>();

	public XPoint BoxCenter { get; } = new XPoint(112.0, 72.0);

	protected XSolidBrush Gray { get; } = new XSolidBrush(XColor.FromArgb(204, 204, 204));

	public static string PdfSharpTechnology
	{
		get
		{
			if (Capabilities.Build.IsCoreBuild)
			{
				return "core";
			}
			if (Capabilities.Build.IsGdiBuild)
			{
				return "gdi";
			}
			if (Capabilities.Build.IsWpfBuild)
			{
				return "wpf";
			}
			throw new NotImplementedException("Unknown build.");
		}
	}

	public PdfDocument Document
	{
		get
		{
			return _document ?? throw new InvalidOperationException("Document was not yet set.");
		}
		private set
		{
			_document = value;
			_pdfBytes = Array.Empty<byte>();
		}
	}

	public PdfPage Page
	{
		get
		{
			return _page ?? throw new InvalidOperationException("Page must not be null.");
		}
		private set
		{
			_page = value;
		}
	}

	public XGraphics XGraphics
	{
		get
		{
			return _xgfx ?? throw new InvalidOperationException("XGraphics must not be null.");
		}
		private set
		{
			_xgfx = value;
		}
	}

	public byte[]? PdfBytes
	{
		get
		{
			return _pdfBytes;
		}
		private set
		{
			_pdfBytes = value ?? Array.Empty<byte>();
			_document = null;
			_page = null;
		}
	}

	public byte[] PngBytes
	{
		get
		{
			return _pngBytes;
		}
		private set
		{
			_pngBytes = Array.Empty<byte>();
		}
	}

	public byte[] ComparisonBytes
	{
		get
		{
			return _comparisonBytes;
		}
		private set
		{
			_comparisonBytes = value ?? Array.Empty<byte>();
		}
	}

	public void BeginPdfDocument()
	{
		PdfDocument pdfDocument = new PdfDocument();
		pdfDocument.Info.Author = "PDFsharp team";
		pdfDocument.PageLayout = PdfPageLayout.SinglePage;
		Document = pdfDocument;
	}

	public void EndPdfDocument()
	{
		MemoryStream memoryStream = new MemoryStream();
		Document.Save(memoryStream);
		Page = null;
		XGraphics = null;
		byte[] pdfBytes = memoryStream.ToArray();
		PdfBytes = pdfBytes;
	}

	public XGraphics BeginPdfPage()
	{
		return BeginPdfPage(XUnit.FromPoint(360.0), XUnit.FromPoint(480.0), XGraphicsUnit.Presentation);
	}

	public XGraphics BeginPdfPage(XUnit width, XUnit height, XGraphicsUnit graphicsUnit, XPageDirection pageDirection = XPageDirection.Downwards)
	{
		PdfPage pdfPage = Document.AddPage();
		pdfPage.Width = width;
		pdfPage.Height = height;
		XGraphics xGraphics = PdfSharp.Drawing.XGraphics.FromPdfPage(pdfPage, XGraphicsPdfPageOptions.Append, graphicsUnit, pageDirection);
		if (graphicsUnit != XGraphicsUnit.Point)
		{
			width.ConvertType(graphicsUnit);
			height.ConvertType(graphicsUnit);
		}
		xGraphics.DrawRectangle(rect: new XRect(0.5, 0.5, width.Presentation - 1.0, height.Presentation - 1.0), brush: XBrushes.WhiteSmoke);
		Page = pdfPage;
		XGraphics = xGraphics;
		return xGraphics;
	}

	public void EndPdfPage()
	{
		if (_page != null)
		{
			_page.Close();
			_page = null;
		}
	}

	public void GenerateParallelComparisonDocument()
	{
		PdfDocument pdfDocument = new PdfDocument();
		PdfPage pdfPage = pdfDocument.AddPage();
		pdfPage.Width = XUnit.FromPoint(720.0);
		pdfPage.Height = XUnit.FromPoint(480.0);
		XGraphics gfx = PdfSharp.Drawing.XGraphics.FromPdfPage(pdfPage);
		double point = pdfPage.Width.Point;
		double point2 = pdfPage.Height.Point;
		XRect box = new XRect(0.0, 0.0, point / 2.0, point2);
		DrawPdfToBox(gfx, box);
		XRect box2 = new XRect(point / 2.0, 0.0, point / 2.0, point2);
		DrawImageToBox(gfx, box2);
		MemoryStream memoryStream = new MemoryStream();
		pdfDocument.Save(memoryStream);
		byte[] comparisonBytes = memoryStream.ToArray();
		ComparisonBytes = comparisonBytes;
	}

	public void GenerateSerialComparisonDocument()
	{
		PdfDocument pdfDocument = new PdfDocument();
		PdfPage pdfPage = pdfDocument.AddPage();
		pdfPage.Width = XUnit.FromPoint(360.0);
		pdfPage.Height = XUnit.FromPoint(480.0);
		XGraphics gfx = PdfSharp.Drawing.XGraphics.FromPdfPage(pdfPage);
		XRect box = new XRect(0.0, 0.0, pdfPage.Width.Point, pdfPage.Height.Point);
		DrawPdfToBox(gfx, box);
		pdfPage = pdfDocument.AddPage();
		pdfPage.Width = XUnit.FromPoint(360.0);
		pdfPage.Height = XUnit.FromPoint(480.0);
		gfx = PdfSharp.Drawing.XGraphics.FromPdfPage(pdfPage);
		DrawImageToBox(gfx, box);
		MemoryStream memoryStream = new MemoryStream();
		pdfDocument.Save(memoryStream);
		byte[] comparisonBytes = memoryStream.ToArray();
		ComparisonBytes = comparisonBytes;
	}

	private void DrawPdfToBox(XGraphics gfx, XRect box)
	{
		if (PdfBytes == null)
		{
			DrawEmptyBox(gfx, box);
			return;
		}
		XPdfForm image = XPdfForm.FromStream(new MemoryStream(PdfBytes));
		gfx.DrawImage(image, box);
	}

	private void DrawImageToBox(XGraphics gfx, XRect box)
	{
		if (PngBytes == null)
		{
			DrawEmptyBox(gfx, box);
			return;
		}
		XImage xImage = XImage.FromStream(new MemoryStream(PngBytes));
		xImage.Interpolate = false;
		gfx.DrawImage(xImage, box);
	}

	private void DrawEmptyBox(XGraphics gfx, XRect box)
	{
		XPen red = XPens.Red;
		gfx.DrawRectangle(red, box);
		gfx.DrawLine(red, box.TopLeft, box.BottomRight);
	}

	public string SaveAndShowFile(byte[]? sourceBytes, string filepath = "", bool startViewer = false)
	{
		if (sourceBytes == null)
		{
			throw new ArgumentNullException("sourceBytes");
		}
		filepath = IOUtility.GetTempFullFileName(filepath, GetFileExtension(sourceBytes));
		using FileStream fileStream = File.Create(filepath);
		fileStream.Write(sourceBytes, 0, sourceBytes.Length);
		fileStream.Close();
		if (startViewer)
		{
			PdfFileUtility.ShowDocument(filepath);
		}
		return filepath;
	}

	private string GetFileExtension(byte[] sourceBytes)
	{
		if (sourceBytes == PdfBytes)
		{
			return "pdf";
		}
		if (sourceBytes == PngBytes)
		{
			return "png";
		}
		if (sourceBytes == ComparisonBytes)
		{
			return "pdf";
		}
		return "";
	}

	[Obsolete("Use a XxxUtility class.")]
	public string SaveAndShowPdfDocument(string filepath, bool startViewer = false)
	{
		return SaveAndShowFile(PdfBytes, filepath, startViewer);
	}

	[Obsolete("Use a XxxUtility class.")]
	public string SaveAndShowPngImage(string filepath, bool startViewer = false)
	{
		return SaveAndShowFile(PngBytes, filepath, startViewer);
	}

	[Obsolete("Use a XxxUtility class.")]
	public string SaveAndShowComparisonDocument(string filepath, bool startViewer = false)
	{
		return SaveAndShowFile(ComparisonBytes, filepath, startViewer);
	}

	[Obsolete("Use a XxxUtility class.")]
	public void SaveStreamToFile(Stream stream, string path)
	{
		int num = (int)stream.Length;
		byte[] buffer = new byte[num];
		stream.Read(buffer, 0, num);
		using FileStream fileStream = new FileStream(path, FileMode.Create);
		fileStream.Write(buffer, 0, num);
	}

	public void BeginImage()
	{
	}

	public void EndPngImage()
	{
	}
}
