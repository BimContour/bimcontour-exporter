using System;
using PdfSharp.Diagnostics;
using PdfSharp.Drawing;

namespace PdfSharp.Pdf.Advanced;

internal abstract class PdfDictionaryWithContentStream : PdfDictionary, IContentStream
{
	public class Keys : PdfStream.Keys
	{
		[KeyInfo(KeyType.Dictionary | KeyType.Optional, typeof(PdfResources))]
		public const string Resources = "/Resources";
	}

	private PdfResources? _resources;

	internal PdfResources Resources
	{
		get
		{
			PdfResources pdfResources = _resources;
			if (pdfResources == null)
			{
				PdfResources pdfResources2 = ((PdfResources)Elements.GetValue("/Resources", VCF.Create)) ?? NRT.ThrowOnNull<PdfResources>();
				PdfResources pdfResources3 = pdfResources2;
				_resources = pdfResources2;
				pdfResources = pdfResources3;
			}
			return pdfResources;
		}
	}

	PdfResources IContentStream.Resources => Resources;

	protected PdfDictionaryWithContentStream()
	{
	}

	protected PdfDictionaryWithContentStream(PdfDocument document)
		: base(document)
	{
	}

	protected PdfDictionaryWithContentStream(PdfDictionary dict)
		: base(dict)
	{
	}

	internal string GetFontName(XGlyphTypeface glyphTypeface, FontType fontType, out PdfFont pdfFont)
	{
		pdfFont = _document.FontTable.GetOrCreateFont(glyphTypeface, fontType);
		return Resources.AddFont(pdfFont);
	}

	string IContentStream.GetFontName(XGlyphTypeface glyphTypeface, FontType fontType, out PdfFont pdfFont)
	{
		return GetFontName(glyphTypeface, fontType, out pdfFont);
	}

	internal string GetFontName(string idName, byte[] fontData, out PdfFont pdfFont)
	{
		pdfFont = _document.FontTable.GetFont(idName, fontData);
		return Resources.AddFont(pdfFont);
	}

	string IContentStream.GetFontName(string idName, byte[] fontData, out PdfFont pdfFont)
	{
		return GetFontName(idName, fontData, out pdfFont);
	}

	internal string GetImageName(XImage image)
	{
		PdfImage image2 = _document.ImageTable.GetImage(image);
		return Resources.AddImage(image2);
	}

	string IContentStream.GetImageName(XImage image)
	{
		throw new NotImplementedException();
	}

	internal string GetFormName(XForm form)
	{
		PdfFormXObject form2 = _document.FormTable.GetForm(form);
		return Resources.AddForm(form2);
	}

	string IContentStream.GetFormName(XForm form)
	{
		throw new NotImplementedException();
	}
}
