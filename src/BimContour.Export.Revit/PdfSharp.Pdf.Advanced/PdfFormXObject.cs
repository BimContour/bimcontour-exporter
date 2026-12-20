using System;
using PdfSharp.Diagnostics;
using PdfSharp.Drawing;

namespace PdfSharp.Pdf.Advanced;

internal sealed class PdfFormXObject : PdfXObject, IContentStream
{
	public new sealed class Keys : PdfXObject.Keys
	{
		[KeyInfo(KeyType.Name | KeyType.Optional)]
		public const string Type = "/Type";

		[KeyInfo(KeyType.Name | KeyType.Required)]
		public const string Subtype = "/Subtype";

		[KeyInfo(KeyType.Integer | KeyType.Optional)]
		public const string FormType = "/FormType";

		[KeyInfo(KeyType.Rectangle | KeyType.Required)]
		public const string BBox = "/BBox";

		[KeyInfo(KeyType.Array | KeyType.Optional)]
		public const string Matrix = "/Matrix";

		[KeyInfo(KeyType.Dictionary | KeyType.Optional, typeof(PdfResources))]
		public const string Resources = "/Resources";

		[KeyInfo(KeyType.Dictionary | KeyType.Optional)]
		public const string Group = "/Group";

		private static DictionaryMeta? _meta;

		internal static DictionaryMeta Meta => _meta ?? (_meta = KeysBase.CreateMeta(typeof(Keys)));
	}

	private PdfResources? _resources;

	internal double DpiX { get; set; } = 72.0;

	internal double DpiY { get; set; } = 72.0;

	public PdfResources Resources
	{
		get
		{
			if (_resources == null)
			{
				_resources = ((PdfResources)Elements.GetValue("/Resources", VCF.Create)) ?? NRT.ThrowOnNull<PdfResources>();
			}
			return _resources;
		}
	}

	PdfResources IContentStream.Resources => Resources;

	internal override DictionaryMeta Meta => Keys.Meta;

	internal PdfFormXObject(PdfDocument thisDocument)
		: base(thisDocument)
	{
		Elements.SetName("/Type", "/XObject");
		Elements.SetName("/Subtype", "/Form");
	}

	internal PdfFormXObject(PdfDocument thisDocument, XForm form)
		: base(thisDocument)
	{
		Elements.SetName("/Type", "/XObject");
		Elements.SetName("/Subtype", "/Form");
	}

	internal PdfFormXObject(PdfDocument thisDocument, PdfImportedObjectTable importedObjectTable, XPdfForm form)
		: base(thisDocument)
	{
		Elements.SetName("/Type", "/XObject");
		Elements.SetName("/Subtype", "/Form");
		if (form.IsTemplate)
		{
			return;
		}
		PdfPages pages = importedObjectTable.ExternalDocument.Pages;
		if (form.PageNumber < 1 || form.PageNumber > pages.Count)
		{
			PSSR.ImportPageNumberOutOfRange(form.PageNumber, pages.Count, form._path);
		}
		PdfPage pdfPage = pages[form.PageNumber - 1];
		PdfItem pdfItem = pdfPage.Elements["/Resources"];
		if (pdfItem != null)
		{
			PdfObject pdfObject = PdfObject.ImportClosure(importedObjectTable, thisDocument, (!(pdfItem is PdfReference pdfReference)) ? ((PdfDictionary)pdfItem) : pdfReference.Value);
			if (pdfObject.Reference == null)
			{
				thisDocument.IrefTable.Add(pdfObject);
			}
			Elements["/Resources"] = pdfObject.Reference;
		}
		PdfRectangle rectangle = pdfPage.Elements.GetRectangle("/MediaBox");
		int num = (pdfPage.Elements.GetInteger("/Rotate") % 360 + 360) % 360;
		if (num == 0)
		{
			Elements["/BBox"] = rectangle;
		}
		else
		{
			Elements["/BBox"] = rectangle;
			XMatrix matrix = default;
			double width = rectangle.Width;
			double height = rectangle.Height;
			matrix.RotateAtPrepend(-num, new XPoint(width / 2.0, height / 2.0));
			double num2 = (height - width) / 2.0;
			switch (num)
			{
			case 90:
				if (height > width)
				{
					matrix.TranslatePrepend(num2, num2);
				}
				else
				{
					matrix.TranslatePrepend(num2, num2);
				}
				break;
			case 270:
				if (height > width)
				{
					matrix.TranslatePrepend(0.0 - num2, 0.0 - num2);
				}
				else
				{
					matrix.TranslatePrepend(0.0 - num2, 0.0 - num2);
				}
				break;
			}
			Elements.SetMatrix("/Matrix", matrix);
		}
		PdfContent pdfContent = pdfPage.Contents.CreateSingleContent();
		pdfContent.Compressed = true;
		PdfItem pdfItem2 = pdfContent.Elements["/Filter"];
		if (pdfItem2 != null)
		{
			Elements["/Filter"] = pdfItem2.Clone();
		}
		Stream = pdfContent.Stream;
		Elements.SetInteger("/Length", pdfContent.Stream.Value.Length);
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

	string IContentStream.GetImageName(XImage image)
	{
		throw new NotImplementedException();
	}

	string IContentStream.GetFormName(XForm form)
	{
		throw new NotImplementedException();
	}
}
