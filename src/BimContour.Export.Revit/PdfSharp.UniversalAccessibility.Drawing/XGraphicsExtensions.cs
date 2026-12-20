using System;
using PdfSharp.Drawing;
using PdfSharp.Pdf.Annotations;

namespace PdfSharp.UniversalAccessibility.Drawing;

internal static class XGraphicsExtensions
{
	public static void DrawString(this XGraphics gfx, string text, XFont font, XBrush brush, double x, double y, XStringFormat format, PdfBlockLevelElementTag tag)
	{
		StructureBuilder structureBuilder = GetStructureBuilder(gfx);
		structureBuilder.BeginElement(tag);
		gfx.DrawString(text, font, brush, x, y, format);
		structureBuilder.End();
	}

	public static void DrawString(this XGraphics gfx, string text, XFont font, XBrush brush, double x, double y, XStringFormat format, PdfInlineLevelElementTag tag)
	{
		StructureBuilder structureBuilder = GetStructureBuilder(gfx);
		structureBuilder.BeginElement(tag);
		gfx.DrawString(text, font, brush, x, y, format);
		structureBuilder.End();
	}

	public static void DrawString(this XGraphics gfx, string text, XFont font, XBrush brush, XPoint point, XStringFormat format, PdfBlockLevelElementTag tag)
	{
		gfx.DrawString(text, font, brush, point.X, point.Y, format, tag);
	}

	public static void DrawString(this XGraphics gfx, string text, XFont font, XBrush brush, XPoint point, XStringFormat format, PdfInlineLevelElementTag tag)
	{
		gfx.DrawString(text, font, brush, point.X, point.Y, format, tag);
	}

	public static void DrawString(this XGraphics gfx, string text, XFont font, XBrush brush, double x, double y, PdfBlockLevelElementTag tag)
	{
		gfx.DrawString(text, font, brush, x, y, XStringFormats.Default, tag);
	}

	public static void DrawString(this XGraphics gfx, string text, XFont font, XBrush brush, double x, double y, PdfInlineLevelElementTag tag)
	{
		gfx.DrawString(text, font, brush, x, y, XStringFormats.Default, tag);
	}

	public static void DrawString(this XGraphics gfx, string text, XFont font, XBrush brush, XPoint point, PdfBlockLevelElementTag tag)
	{
		gfx.DrawString(text, font, brush, point.X, point.Y, tag);
	}

	public static void DrawString(this XGraphics gfx, string text, XFont font, XBrush brush, XPoint point, PdfInlineLevelElementTag tag)
	{
		gfx.DrawString(text, font, brush, point.X, point.Y, tag);
	}

	public static void DrawAbbreviation(this XGraphics gfx, string abbreviation, string expandedText, XFont font, XBrush brush, double x, double y, XStringFormat format, PdfInlineLevelElementTag tag)
	{
		StructureBuilder structureBuilder = GetStructureBuilder(gfx);
		structureBuilder.BeginElement(tag);
		gfx.DrawString(abbreviation, font, brush, x, y, format);
		structureBuilder.SetExpandedText(expandedText);
		structureBuilder.End();
	}

	public static void DrawAbbreviation(this XGraphics gfx, string abbreviation, string expandedText, XFont font, XBrush brush, double x, double y, XStringFormat format)
	{
		gfx.DrawAbbreviation(abbreviation, expandedText, font, brush, x, y, format, PdfInlineLevelElementTag.Span);
	}

	public static void DrawAbbreviation(this XGraphics gfx, string abbreviation, string expandedText, XFont font, XBrush brush, XPoint point, XStringFormat format)
	{
		gfx.DrawAbbreviation(abbreviation, expandedText, font, brush, point.X, point.Y, format);
	}

	public static void DrawAbbreviation(this XGraphics gfx, string abbreviation, string expandedText, XFont font, XBrush brush, double x, double y)
	{
		gfx.DrawAbbreviation(abbreviation, expandedText, font, brush, x, y, XStringFormats.Default);
	}

	public static void DrawAbbreviation(this XGraphics gfx, string abbreviation, string expandedText, XFont font, XBrush brush, XPoint point)
	{
		gfx.DrawAbbreviation(abbreviation, expandedText, font, brush, point.X, point.Y, XStringFormats.Default);
	}

	public static void DrawImage(this XGraphics gfx, XImage image, double x, double y, string altText, XRect boundingBox)
	{
		StructureBuilder structureBuilder = GetStructureBuilder(gfx);
		structureBuilder.BeginElement(PdfIllustrationElementTag.Figure, altText, boundingBox);
		gfx.DrawImage(image, x, y);
		structureBuilder.End();
	}

	public static void DrawImage(this XGraphics gfx, XImage image, double x, double y, double width, double height, string altText, XRect boundingBox)
	{
		StructureBuilder structureBuilder = GetStructureBuilder(gfx);
		structureBuilder.BeginElement(PdfIllustrationElementTag.Figure, altText, boundingBox);
		gfx.DrawImage(image, x, y, width, height);
		structureBuilder.End();
	}

	public static void DrawImage(this XGraphics gfx, XImage image, XPoint point, string altText, XRect boundingBox)
	{
		gfx.DrawImage(image, point.X, point.Y, altText, boundingBox);
	}

	public static void DrawImage(this XGraphics gfx, XImage image, XPoint point, double width, double height, string altText, XRect boundingBox)
	{
		gfx.DrawImage(image, point.X, point.Y, width, height, altText, boundingBox);
	}

	public static void DrawImage(this XGraphics gfx, XImage image, XRect rect, string altText, XRect boundingBox)
	{
		gfx.DrawImage(image, rect.X, rect.Y, rect.Width, rect.Height, altText, boundingBox);
	}

	public static void DrawImage(this XGraphics gfx, XImage image, double x, double y, string altText)
	{
		XRect boundingBox = GetBoundingBox(image, x, y);
		gfx.DrawImage(image, x, y, altText, boundingBox);
	}

	public static void DrawImage(this XGraphics gfx, XImage image, double x, double y, double width, double height, string altText)
	{
		XRect boundingBox = GetBoundingBox(image, x, y, width, height);
		gfx.DrawImage(image, x, y, width, height, altText, boundingBox);
	}

	public static void DrawImage(this XGraphics gfx, XImage image, XPoint point, string altText)
	{
		gfx.DrawImage(image, point.X, point.Y, altText);
	}

	public static void DrawImage(this XGraphics gfx, XImage image, XPoint point, double width, double height, string altText)
	{
		gfx.DrawImage(image, point.X, point.Y, width, height, altText);
	}

	public static void DrawImage(this XGraphics gfx, XImage image, XRect rect, string altText)
	{
		gfx.DrawImage(image, rect.X, rect.Y, rect.Width, rect.Height, altText);
	}

	private static XRect GetBoundingBox(XImage image, double x, double y)
	{
		return GetBoundingBox(image, x, y, image.PointWidth, image.PointHeight);
	}

	private static XRect GetBoundingBox(XImage image, double x, double y, double width, double height)
	{
		return new XRect(x, y, width, height);
	}

	public static void DrawLink(this XGraphics gfx, string s, XFont font, XBrush brush, double x, double y, XStringFormat format, PdfLinkAnnotation linkAnnotation, string altText)
	{
		StructureBuilder structureBuilder = GetStructureBuilder(gfx);
		structureBuilder.BeginElement(linkAnnotation, altText);
		gfx.DrawString(s, font, brush, x, y, format);
		structureBuilder.End();
	}

	public static void DrawLink(this XGraphics gfx, string s, XFont font, XBrush brush, XPoint point, XStringFormat format, PdfLinkAnnotation linkAnnotation, string altText)
	{
		gfx.DrawLink(s, font, brush, point.X, point.Y, format, linkAnnotation, altText);
	}

	public static void DrawLink(this XGraphics gfx, string s, XFont font, XBrush brush, double x, double y, PdfLinkAnnotation linkAnnotation, string altText)
	{
		gfx.DrawLink(s, font, brush, x, y, XStringFormats.Default, linkAnnotation, altText);
	}

	public static void DrawLink(this XGraphics gfx, string s, XFont font, XBrush brush, XPoint point, PdfLinkAnnotation linkAnnotation, string altText)
	{
		gfx.DrawLink(s, font, brush, point.X, point.Y, XStringFormats.Default, linkAnnotation, altText);
	}

	public static void DrawListItem(this XGraphics gfx, string label, string text, XFont font, XBrush brush, double x, double y, double labelWidth, XStringFormat format)
	{
		StructureBuilder structureBuilder = GetStructureBuilder(gfx);
		structureBuilder.BeginElement(PdfBlockLevelElementTag.LI);
		structureBuilder.BeginElement(PdfBlockLevelElementTag.Lbl);
		gfx.DrawString(label, font, brush, x, y);
		structureBuilder.End();
		structureBuilder.BeginElement(PdfBlockLevelElementTag.LBody);
		gfx.DrawString(text, font, brush, x + labelWidth, y);
		structureBuilder.End();
		structureBuilder.End();
	}

	public static void DrawListItem(this XGraphics gfx, string label, string text, XFont font, XBrush brush, XPoint point, double labelWidth, XStringFormat format)
	{
		gfx.DrawListItem(label, text, font, brush, point.X, point.Y, labelWidth, format);
	}

	public static void DrawListItem(this XGraphics gfx, string label, string text, XFont font, XBrush brush, double x, double y, double labelWidth)
	{
		gfx.DrawListItem(label, text, font, brush, x, y, labelWidth, XStringFormats.Default);
	}

	public static void DrawListItem(this XGraphics gfx, string label, string text, XFont font, XBrush brush, XPoint point, double labelWidth)
	{
		gfx.DrawListItem(label, text, font, brush, point.X, point.Y, labelWidth);
	}

	private static UAManager GetUAManager(XGraphics gfx)
	{
		return (gfx.PdfPage ?? throw new InvalidOperationException("Graphics object must belong to a PDF document page.")).Owner._uaManager ?? throw new InvalidOperationException("Document is not a PDF/UA document.");
	}

	private static StructureBuilder GetStructureBuilder(XGraphics gfx)
	{
		return GetUAManager(gfx).StructureBuilder;
	}
}
