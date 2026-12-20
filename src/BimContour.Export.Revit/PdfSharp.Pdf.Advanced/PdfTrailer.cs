using System;
using System.Linq;
using PdfSharp.Pdf.IO;
using PdfSharp.Pdf.Internal;
using PdfSharp.Pdf.Security;

namespace PdfSharp.Pdf.Advanced;

internal class PdfTrailer : PdfDictionary
{
	internal class Keys : KeysBase
	{
		[KeyInfo(KeyType.Integer | KeyType.Required)]
		public const string Size = "/Size";

		[KeyInfo(KeyType.Integer | KeyType.Optional)]
		public const string Prev = "/Prev";

		[KeyInfo(KeyType.Dictionary | KeyType.Required, typeof(PdfCatalog))]
		public const string Root = "/Root";

		[KeyInfo(KeyType.Dictionary | KeyType.Optional, typeof(PdfStandardSecurityHandler))]
		public const string Encrypt = "/Encrypt";

		[KeyInfo(KeyType.Dictionary | KeyType.Optional, typeof(PdfDocumentInformation))]
		public const string Info = "/Info";

		[KeyInfo(KeyType.Array | KeyType.Optional)]
		public const string ID = "/ID";

		[KeyInfo(KeyType.Integer | KeyType.Optional)]
		public const string XRefStm = "/XRefStm";

		private static DictionaryMeta? _meta;

		public static DictionaryMeta Meta => _meta ?? (_meta = KeysBase.CreateMeta(typeof(Keys)));
	}

	internal PdfStandardSecurityHandler? SecurityHandlerInternal;

	public int Size
	{
		get
		{
			return Elements.GetInteger("/Size");
		}
		set
		{
			Elements.SetInteger("/Size", value);
		}
	}

	public PdfDocumentInformation Info => (PdfDocumentInformation)Elements.GetValue("/Info", VCF.CreateIndirect);

	public PdfCatalog Root => (PdfCatalog)Elements.GetValue("/Root", VCF.CreateIndirect);

	public PdfTrailer? PreviousTrailer { get; set; }

	public PdfStandardSecurityHandler SecurityHandler => SecurityHandlerInternal ?? (SecurityHandlerInternal = (PdfStandardSecurityHandler)Elements.GetValue("/Encrypt", VCF.CreateIndirect));

	public PdfStandardSecurityHandler? EffectiveSecurityHandler => SecurityHandlerInternal?.GetIfEncryptionIsActive();

	internal override DictionaryMeta Meta => Keys.Meta;

	public PdfTrailer(PdfDocument document)
		: base(document)
	{
		_document = document;
	}

	public PdfTrailer(PdfCrossReferenceStream trailer)
		: base(trailer._document)
	{
		_document = trailer._document;
		SecurityHandlerInternal = trailer.SecurityHandlerInternal;
		PdfReference reference = trailer.Elements.GetReference("/Info");
		if (reference != null)
		{
			Elements.SetReference("/Info", reference);
		}
		Elements.SetReference("/Root", trailer.Elements.GetReference("/Root"));
		Elements.SetInteger("/Size", trailer.Elements.GetInteger("/Size"));
		PdfArray array = trailer.Elements.GetArray("/ID");
		if (array != null)
		{
			Elements.SetValue("/ID", array);
		}
	}

	public string GetDocumentID(int index)
	{
		if ((index < 0 || index > 1) ? true : false)
		{
			throw new ArgumentOutOfRangeException("index", index, "Index must be 0 or 1.");
		}
		if (!(Elements["/ID"] is PdfArray pdfArray) || pdfArray.Elements.Count < 2)
		{
			return "";
		}
		if (pdfArray.Elements[index] is PdfString pdfString)
		{
			if ((pdfString.Flags & PdfStringFlags.Unicode) != 0)
			{
				return new string(new char[2] { 'þ', 'ÿ' }) + new string(pdfString.Value.SelectMany((char x) => new char[2]
				{
					(char)(x / 256),
					(char)(x % 256)
				}).ToArray());
			}
			return pdfString.Value;
		}
		return "";
	}

	public void SetDocumentID(int index, string value)
	{
		if ((index < 0 || index > 1) ? true : false)
		{
			throw new ArgumentOutOfRangeException("index", index, "Index must be 0 or 1.");
		}
		PdfArray pdfArray = Elements["/ID"] as PdfArray;
		if (pdfArray == null || pdfArray.Elements.Count < 2)
		{
			pdfArray = CreateNewDocumentIDs();
		}
		pdfArray.Elements[index] = new PdfString(value, PdfStringFlags.HexLiteral);
	}

	internal PdfArray CreateNewDocumentIDs()
	{
		PdfArray pdfArray = new PdfArray(_document);
		byte[] array = Guid.NewGuid().ToByteArray();
		string value = PdfEncoders.RawEncoding.GetString(array, 0, array.Length);
		pdfArray.Elements.Add(new PdfString(value, PdfStringFlags.HexLiteral));
		pdfArray.Elements.Add(new PdfString(value, PdfStringFlags.HexLiteral));
		Elements["/ID"] = pdfArray;
		return pdfArray;
	}

	internal override void WriteObject(PdfWriter writer)
	{
		_elements?.Remove("/XRefStm");
		PdfStandardSecurityHandler effectiveSecurityHandler = writer.EffectiveSecurityHandler;
		writer.EffectiveSecurityHandler = null;
		base.WriteObject(writer);
		writer.EffectiveSecurityHandler = effectiveSecurityHandler;
	}

	internal void Finish()
	{
		PdfTrailer pdfTrailer = _document.Trailer;
		do
		{
			if (pdfTrailer.Elements["/Root"] is PdfReference { Value: null } pdfReference)
			{
				PdfReference value = _document.IrefTable[pdfReference.ObjectID];
				_document.Trailer.Elements["/Root"] = value;
			}
			pdfTrailer = pdfTrailer.PreviousTrailer;
		}
		while (pdfTrailer != null);
		if (_document.Trailer.Elements["/Info"] is PdfReference { Value: null } pdfReference2)
		{
			PdfReference value = _document.IrefTable[pdfReference2.ObjectID];
			_document.Trailer.Elements["/Info"] = value;
		}
		if (_document.Trailer.Elements["/Encrypt"] is PdfReference pdfReference3)
		{
			PdfReference value = _document.IrefTable[pdfReference3.ObjectID];
			_document.Trailer.Elements["/Encrypt"] = value;
			PdfStandardSecurityHandler securityHandlerInternal = _document.Trailer.SecurityHandlerInternal;
			securityHandlerInternal.Reference = null;
			value.Value = securityHandlerInternal;
		}
		Elements.Remove("/Prev");
		_document.IrefTable.IsUnderConstruction = false;
	}
}
