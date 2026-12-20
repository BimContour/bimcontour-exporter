using System;
using PdfSharp.Diagnostics;
using PdfSharp.Drawing;
using PdfSharp.Pdf.Advanced;

namespace PdfSharp.Pdf.Annotations;

internal abstract class PdfAnnotation : PdfDictionary
{
	public class Keys : KeysBase
	{
		[KeyInfo(KeyType.Name | KeyType.Optional, FixedValue = "Annot")]
		public const string Type = "/Type";

		[KeyInfo(KeyType.Name | KeyType.Required)]
		public const string Subtype = "/Subtype";

		[KeyInfo(KeyType.Rectangle | KeyType.Required)]
		public const string Rect = "/Rect";

		[KeyInfo(KeyType.TextString | KeyType.Optional)]
		public const string Contents = "/Contents";

		[KeyInfo(KeyType.TextString | KeyType.Optional)]
		public const string NM = "/NM";

		[KeyInfo(KeyType.Date | KeyType.Optional)]
		public const string M = "/M";

		[KeyInfo("1.1", KeyType.Integer | KeyType.Optional)]
		public const string F = "/F";

		[KeyInfo("1.2", KeyType.Dictionary | KeyType.Optional)]
		public const string BS = "/BS";

		[KeyInfo("1.2", KeyType.Dictionary | KeyType.Optional)]
		public const string AP = "/AP";

		[KeyInfo("1.2", KeyType.Dictionary | KeyType.Optional)]
		public const string AS = "/AS";

		[KeyInfo(KeyType.Array | KeyType.Optional)]
		public const string Border = "/Border";

		[KeyInfo("1.1", KeyType.Array | KeyType.Optional)]
		public const string C = "/C";

		[KeyInfo("1.3", KeyType.Integer | KeyType.Optional)]
		public const string StructParent = "/StructParent";

		[KeyInfo("1.1", KeyType.Dictionary | KeyType.Optional)]
		public const string A = "/A";

		[KeyInfo(KeyType.TextString | KeyType.Optional)]
		public const string T = "/T";

		[KeyInfo(KeyType.Dictionary | KeyType.Optional)]
		public const string Popup = "/Popup";

		[KeyInfo(KeyType.Real | KeyType.Optional)]
		public const string CA = "/CA";

		[KeyInfo("1.5", KeyType.TextString | KeyType.Optional)]
		public const string Subj = "/Subj";
	}

	private PdfAnnotations? _parent;

	public PdfAnnotationFlags Flags
	{
		get
		{
			return (PdfAnnotationFlags)Elements.GetInteger("/F");
		}
		set
		{
			Elements.SetInteger("/F", (int)value);
			Elements.SetDateTime("/M", DateTime.Now);
		}
	}

	public PdfAnnotations Parent
	{
		get
		{
			return _parent ?? NRT.ThrowOnNull<PdfAnnotations>();
		}
		set
		{
			_parent = value;
		}
	}

	public PdfRectangle Rectangle
	{
		get
		{
			return Elements.GetRectangle("/Rect", create: true);
		}
		set
		{
			Elements.SetRectangle("/Rect", value);
			Elements.SetDateTime("/M", DateTime.Now);
		}
	}

	public string Title
	{
		get
		{
			return Elements.GetString("/T", create: true);
		}
		set
		{
			Elements.SetString("/T", value);
			Elements.SetDateTime("/M", DateTime.Now);
		}
	}

	public string Subject
	{
		get
		{
			return Elements.GetString("/Subj", create: true);
		}
		set
		{
			Elements.SetString("/Subj", value);
			Elements.SetDateTime("/M", DateTime.Now);
		}
	}

	public string Contents
	{
		get
		{
			return Elements.GetString("/Contents", create: true);
		}
		set
		{
			Elements.SetString("/Contents", value);
			Elements.SetDateTime("/M", DateTime.Now);
		}
	}

	public XColor Color
	{
		get
		{
			PdfItem pdfItem = Elements["/C"];
			if (pdfItem is PdfReference pdfReference)
			{
				pdfItem = pdfReference.Value;
			}
			if (pdfItem is PdfArray pdfArray && pdfArray.Elements.Count == 3)
			{
				return XColor.FromArgb((int)(pdfArray.Elements.GetReal(0) * 255.0), (int)(pdfArray.Elements.GetReal(1) * 255.0), (int)(pdfArray.Elements.GetReal(2) * 255.0));
			}
			return XColors.Black;
		}
		set
		{
			PdfArray value2 = new PdfArray(Owner, new PdfReal((double)(int)value.R / 255.0), new PdfReal((double)(int)value.G / 255.0), new PdfReal((double)(int)value.B / 255.0));
			Elements["/C"] = value2;
			Elements.SetDateTime("/M", DateTime.Now);
		}
	}

	public double Opacity
	{
		get
		{
			if (!Elements.ContainsKey("/CA"))
			{
				return 1.0;
			}
			return Elements.GetReal("/CA", create: true);
		}
		set
		{
			if ((value < 0.0 || value > 1.0) ? true : false)
			{
				throw new ArgumentOutOfRangeException("value", value, "Opacity must be a value in the range from 0 to 1.");
			}
			Elements.SetReal("/CA", value);
			Elements.SetDateTime("/M", DateTime.Now);
		}
	}

	protected PdfAnnotation()
	{
		Initialize();
	}

	protected PdfAnnotation(PdfDocument document)
		: base(document)
	{
		Initialize();
	}

	internal PdfAnnotation(PdfDictionary dict)
		: base(dict)
	{
	}

	private void Initialize()
	{
		Elements.SetName("/Type", "/Annot");
		Elements.SetString("/NM", Guid.NewGuid().ToString("D"));
		Elements.SetDateTime("/M", DateTime.Now);
	}

	[Obsolete("Use 'Parent.Remove(this)'")]
	public void Delete()
	{
		Parent.Remove(this);
	}
}
