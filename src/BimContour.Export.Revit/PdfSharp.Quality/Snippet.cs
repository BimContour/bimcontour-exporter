using System;
using System.Collections.Generic;
using PdfSharp.Drawing;
using PdfSharp.Pdf;

namespace PdfSharp.Quality;

internal abstract class Snippet : FeatureAndSnippetBase
{
	private XFont? _fontStd;

	private XFont? _fontHeader;

	public string Title { get; set; } = "";

	public string PathName { get; set; } = "snippets/path-not-specified-in-snippet/";

	protected BoxOptions BoxOption { get; set; } = BoxOptions.Tile;

	public bool Cleanroom { get; set; }

	public bool NoGraphic { get; set; }

	public bool NoText { get; set; }

	public static string FontNameStd { get; } = "Arial";

	public XFont FontStd => _fontStd ?? (_fontStd = new XFont(FontNameStd, 12.0, XFontStyleEx.Regular, new XPdfFontOptions(PdfFontEncoding.Unicode)));

	public XFont FontHeader => _fontHeader ?? (_fontHeader = new XFont(FontNameStd, 9.0, XFontStyleEx.Regular, new XPdfFontOptions(PdfFontEncoding.Unicode)));

	protected static XRect RectBox { get; } = new XRect(0.0, 0.0, 224.0, 144.0);

	protected static XPoint[] Pentagram
	{
		get
		{
			int[] array = new int[5] { 0, 3, 1, 4, 2 };
			XPoint[] array2 = new XPoint[5];
			for (int i = 0; i < 5; i++)
			{
				double num = (double)(array[i] * 2) * Math.PI / 5.0 - Math.PI / 10.0;
				array2[i].X = Math.Cos(num);
				array2[i].Y = Math.Sin(num);
			}
			return array2;
		}
	}

	protected void DrawNotSupportedFeature(XGraphics gfx)
	{
		string s = "This feature is not supported in " + FeatureAndSnippetBase.PdfSharpTechnology + ".";
		gfx.DrawString(s, FontStd, XBrushes.DarkSlateGray, 10.0, 10.0);
	}

	public void DrawHeader(XGraphics gfx, string renderTarget)
	{
		if (!Cleanroom && !NoText)
		{
			string s = GetType().Name + " - " + FeatureAndSnippetBase.PdfSharpTechnology + " - " + renderTarget;
			gfx.DrawString(s, FontHeader, XBrushes.DarkSlateGray, 240.0, 0.0, XStringFormats.TopCenter);
		}
	}

	public void DrawHeader(string renderTarget)
	{
		DrawHeader(XGraphics, renderTarget);
	}

	public void DrawPdfHeader()
	{
		DrawHeader("PDF");
	}

	public void DrawPngHeader()
	{
		DrawHeader("PNG");
	}

	public abstract void RenderSnippet(XGraphics gfx);

	public void RenderSnippet()
	{
		RenderSnippet(XGraphics);
	}

	public void RenderSnippetAsPdf()
	{
		RenderSnippetAsPdf(XUnit.FromPoint(360.0), XUnit.FromPoint(480.0), XGraphicsUnit.Presentation, XPageDirection.Downwards);
	}

	public void RenderSnippetAsPdf(XUnit width, XUnit height, XGraphicsUnit graphicsUnit, XPageDirection pageDirection)
	{
		BeginPdfDocument();
		BeginPdfPage(width, height, graphicsUnit, pageDirection);
		RenderSnippet();
		DrawPdfHeader();
		EndPdfPage();
		EndPdfDocument();
	}

	public void RenderSnippetAsPng()
	{
	}

	public PdfPage CreatePdfPage(PdfDocument doc)
	{
		PdfPage pdfPage = doc.AddPage();
		pdfPage.Width = XUnit.FromPresentation(480.0);
		pdfPage.Height = XUnit.FromPresentation(640.0);
		return pdfPage;
	}

	protected void BeginBox(XGraphics gfx, int n, BoxOptions options, string? description)
	{
		double num = 10.666666666666666;
		double num2 = 12.8;
		double dx = (double)(1 - n % 2) * 224.0 + (double)(2 - n % 2) * num;
		double dy = (double)((n + 1) / 2 - 1) * 144.0 + (double)((n + 1) / 2) * num2;
		gfx.WriteComment($"========== Start Of Box {n} ==========");
		gfx.Save();
		gfx.TranslateTransform(dx, dy);
		if (Cleanroom)
		{
			gfx.WriteComment(">>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>> -- begin of box content");
			return;
		}
		switch (options)
		{
		case BoxOptions.Box:
			gfx.DrawRectangle(XPens.DarkGray, 0.0, 0.0, 224.0, 144.0);
			break;
		case BoxOptions.DrawX:
		{
			XPen pen = new XPen(XColor.FromArgb(202, 202, 202), 3.0);
			gfx.DrawLine(pen, 0.0, 0.0, 224.0, 144.0);
			gfx.DrawLine(pen, 0.0, 144.0, 224.0, 0.0);
			break;
		}
		case BoxOptions.Fill:
			gfx.DrawRectangle(Gray, 0.0, 0.0, 224.0, 144.0);
			break;
		case BoxOptions.Tile:
			DrawTiledBox(gfx, 0.0, 0.0, 224.0, 144.0, 8.0);
			break;
		}
		if (!NoText && !Cleanroom && !string.IsNullOrEmpty(description))
		{
			gfx.DrawString(description, new XFont("Arial", 8.0, XFontStyleEx.Italic), XBrushes.Black, new XRect(0.0, 152.0, 224.0, 0.0), XStringFormats.BaseLineCenter);
		}
		gfx.WriteComment(">>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>> --  begin of box content");
	}

	protected void BeginBox(XGraphics gfx, int boxNumber)
	{
		BeginBox(gfx, boxNumber, BoxOption, null);
	}

	protected void BeginBox(XGraphics gfx, int boxNumber, BoxOptions options)
	{
		BeginBox(gfx, boxNumber, options, null);
	}

	protected void EndBox(XGraphics gfx)
	{
		gfx.WriteComment("<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<< -- end of box content");
		gfx.Restore();
	}

	protected void DrawTiledBox(XGraphics gfx, double x, double y, double width, double height, double delta)
	{
		XGraphicsPath xGraphicsPath = new XGraphicsPath();
		List<XPoint> list = new List<XPoint>
		{
			new XPoint(x, y)
		};
		for (double num = x; num < x + width; num += 2.0 * delta)
		{
			list.Add(new XPoint(num, y + height));
			list.Add(new XPoint(num + delta, y + height));
			list.Add(new XPoint(num + delta, y));
			list.Add(new XPoint(num + 2.0 * delta, y));
		}
		list.Add(new XPoint(x + width, y + height));
		for (double num2 = y + height; num2 > y; num2 -= 2.0 * delta)
		{
			list.Add(new XPoint(x, num2));
			list.Add(new XPoint(x, num2 - delta));
			list.Add(new XPoint(x + width, num2 - delta));
			list.Add(new XPoint(x + width, num2 - 2.0 * delta));
		}
		xGraphicsPath.AddPolygon(list.ToArray());
		gfx.DrawPath(Gray, xGraphicsPath);
	}

	protected static void DrawCenterPoint(XGraphics gfx)
	{
		gfx.DrawEllipse(XBrushes.Red, 111.0, 71.0, 2.0, 2.0);
	}

	protected static void DrawAlignmentGrid(XGraphics gfx, bool highlightHorizontal = false, bool highlightVertical = false)
	{
		gfx.DrawRectangle(rect: new XRect(0.0, 0.0, 224.0, 144.0), pen: XPens.YellowGreen);
		gfx.DrawLine(XPens.YellowGreen, 0.0, 72.0, 224.0, 72.0);
		gfx.DrawLine(XPens.YellowGreen, 112.0, 0.0, 112.0, 144.0);
		if (highlightHorizontal)
		{
			gfx.DrawLine(XPens.Red, 0.0, 72.0, 224.0, 72.0);
		}
		if (highlightVertical)
		{
			gfx.DrawLine(XPens.Red, 112.0, 0.0, 112.0, 144.0);
		}
	}

	protected void DrawArtBox(XGraphics gfx)
	{
		XPen pen = new XPen(XColors.DarkGreen, 1.0)
		{
			DashStyle = XDashStyle.Dot
		};
		gfx.DrawRectangle(pen, 12.0, 12.0, 200.0, 120.0);
		gfx.DrawLine(pen, 12.0, 12.0, 212.0, 132.0);
		gfx.DrawLine(pen, 212.0, 12.0, 12.0, 132.0);
	}

	protected static XPoint[] GetPentagram(double size, XPoint center)
	{
		XPoint[] pentagram = Pentagram;
		for (int i = 0; i < 5; i++)
		{
			pentagram[i].X = pentagram[i].X * size + center.X;
			pentagram[i].Y = pentagram[i].Y * size + center.Y;
		}
		return pentagram;
	}

	public static PdfDocument HelloWorldFactory(string? message = null, bool unicode = false)
	{
		PdfDocument pdfDocument = new PdfDocument();
		pdfDocument.Info.Title = "Created with PDFsharp";
		PdfPage pdfPage = pdfDocument.AddPage();
		using XGraphics xGraphics = PdfSharp.Drawing.XGraphics.FromPdfPage(pdfPage);
		XPdfFontOptions pdfOptions = new XPdfFontOptions(PdfFontEncoding.Unicode);
		XFont font = (unicode ? new XFont(FontNameStd, 20.0, XFontStyleEx.Bold, pdfOptions) : new XFont(FontNameStd, 20.0, XFontStyleEx.Bold));
		xGraphics.DrawString(string.IsNullOrEmpty(message) ? "Hello, World!" : message, font, XBrushes.Black, new XRect(0.0, 0.0, pdfPage.Width.Point, pdfPage.Height.Point), XStringFormats.Center);
		return pdfDocument;
	}

	public static XGraphics GfxForLastPage(PdfDocument doc)
	{
		PdfPages pages = doc.Pages;
		return PdfSharp.Drawing.XGraphics.FromPdfPage(pages[pages.Count - 1]);
	}
}
