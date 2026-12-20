using PdfSharp.Drawing;
using PdfSharp.Pdf.Advanced;
using PdfSharp.Pdf.Internal;

namespace PdfSharp.Pdf.AcroForms;

internal sealed class PdfTextField : PdfAcroField
{
	public new class Keys : PdfAcroField.Keys
	{
		[KeyInfo(KeyType.Integer | KeyType.Optional)]
		public const string MaxLen = "/MaxLen";

		private static DictionaryMeta? _meta;

		internal static DictionaryMeta Meta => _meta ?? (_meta = KeysBase.CreateMeta(typeof(Keys)));
	}

	public string Text
	{
		get
		{
			return Elements.GetString("/V");
		}
		set
		{
			Elements.SetString("/V", value);
			RenderAppearance();
		}
	}

	public XFont Font { get; set; } = new XFont("Courier New", 10.0);

	public XColor ForeColor { get; set; } = XColors.Black;

	public XColor BackColor { get; set; } = XColor.Empty;

	public int MaxLength
	{
		get
		{
			return Elements.GetInteger("/MaxLen");
		}
		set
		{
			Elements.SetInteger("/MaxLen", value);
		}
	}

	public bool MultiLine
	{
		get
		{
			return (Flags & PdfAcroFieldFlags.Multiline) != 0;
		}
		set
		{
			if (value)
			{
				SetFlags |= PdfAcroFieldFlags.Multiline;
			}
			else
			{
				SetFlags &= ~PdfAcroFieldFlags.Multiline;
			}
		}
	}

	public bool Password
	{
		get
		{
			return (Flags & PdfAcroFieldFlags.Password) != 0;
		}
		set
		{
			if (value)
			{
				SetFlags |= PdfAcroFieldFlags.Password;
			}
			else
			{
				SetFlags &= ~PdfAcroFieldFlags.Password;
			}
		}
	}

	internal override DictionaryMeta Meta => Keys.Meta;

	internal PdfTextField(PdfDocument document)
		: base(document)
	{
	}

	internal PdfTextField(PdfDictionary dict)
		: base(dict)
	{
	}

	private void RenderAppearance()
	{
		PdfRectangle rectangle = Elements.GetRectangle("/Rect");
		XForm xForm = new XForm(_document, rectangle.Size);
		XGraphics xGraphics = XGraphics.FromForm(xForm);
		if (BackColor != XColor.Empty)
		{
			xGraphics.DrawRectangle(new XSolidBrush(BackColor), rectangle.ToXRect() - rectangle.Location);
		}
		if (Text.Length > 0)
		{
			xGraphics.DrawString(Text, Font, new XSolidBrush(ForeColor), rectangle.ToXRect() - rectangle.Location + new XPoint(2.0, 0.0), XStringFormats.TopLeft);
		}
		xForm.DrawingFinished();
		xForm.PdfForm.Elements.Add("/FormType", new PdfLiteral("1"));
		PdfDictionary pdfDictionary = Elements["/AP"] as PdfDictionary;
		if (pdfDictionary == null)
		{
			pdfDictionary = new PdfDictionary(_document);
			Elements["/AP"] = pdfDictionary;
		}
		pdfDictionary.Elements["/N"] = xForm.PdfForm.Reference;
		xForm.PdfRenderer.Close();
		PdfFormXObject pdfForm = xForm.PdfForm;
		string text = pdfForm.Stream?.ToString() ?? "";
		text = "/Tx BMC\n" + text + "\nEMC";
		if (pdfForm.Stream != null)
		{
			pdfForm.Stream.Value = new RawEncoding().GetBytes(text);
		}
	}

	internal override void PrepareForSave()
	{
		base.PrepareForSave();
		RenderAppearance();
	}
}
