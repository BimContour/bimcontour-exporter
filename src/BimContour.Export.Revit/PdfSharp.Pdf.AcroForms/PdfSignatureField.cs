using PdfSharp.Pdf.IO;
using PdfSharp.Pdf.Security;

namespace PdfSharp.Pdf.AcroForms;

internal sealed class PdfSignatureField : PdfAcroField
{
	public new class Keys : PdfAcroField.Keys
	{
		[KeyInfo(KeyType.Name | KeyType.Optional)]
		public const string Type = "/Type";

		[KeyInfo(KeyType.Name | KeyType.Required)]
		public const string Filter = "/Filter";

		[KeyInfo(KeyType.Name | KeyType.Optional)]
		public const string SubFilter = "/SubFilter";

		[KeyInfo(KeyType.Array | KeyType.Required)]
		public const string ByteRange = "/ByteRange";

		[KeyInfo(KeyType.String | KeyType.Required)]
		public const string Contents = "/Contents";

		[KeyInfo(KeyType.TextString | KeyType.Optional)]
		public const string Name = "/Name";

		[KeyInfo(KeyType.Date | KeyType.Optional)]
		public const string M = "/M";

		[KeyInfo(KeyType.TextString | KeyType.Optional)]
		public const string Location = "/Location";

		[KeyInfo(KeyType.TextString | KeyType.Optional)]
		public const string Reason = "/Reason";

		private static DictionaryMeta? _meta;

		internal static DictionaryMeta Meta => _meta ?? (_meta = KeysBase.CreateMeta(typeof(Keys)));
	}

	internal override DictionaryMeta Meta => Keys.Meta;

	internal PdfSignatureField(PdfDocument document)
		: base(document)
	{
	}

	internal PdfSignatureField(PdfDictionary dict)
		: base(dict)
	{
	}

	internal override void WriteDictionaryElement(PdfWriter writer, PdfName key)
	{
		if (key.Value == "/Contents")
		{
			PdfStandardSecurityHandler effectiveSecurityHandler = writer.EffectiveSecurityHandler;
			writer.EffectiveSecurityHandler = null;
			base.WriteDictionaryElement(writer, key);
			writer.EffectiveSecurityHandler = effectiveSecurityHandler;
		}
		else
		{
			base.WriteDictionaryElement(writer, key);
		}
	}
}
