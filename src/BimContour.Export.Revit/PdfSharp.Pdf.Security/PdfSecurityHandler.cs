namespace PdfSharp.Pdf.Security;

internal abstract class PdfSecurityHandler : PdfDictionary
{
	internal class Keys : KeysBase
	{
		[KeyInfo(KeyType.Name | KeyType.Required)]
		public const string Filter = "/Filter";

		[KeyInfo("1.3", KeyType.Name | KeyType.Optional)]
		public const string SubFilter = "/SubFilter";

		[KeyInfo(KeyType.Integer | KeyType.Required)]
		public const string V = "/V";

		[KeyInfo("1.4", KeyType.Integer | KeyType.Optional)]
		public const string Length = "/Length";

		[KeyInfo("1.5", KeyType.Dictionary | KeyType.Optional, typeof(PdfCryptFilters))]
		public const string CF = "/CF";

		[KeyInfo("1.5", KeyType.Name | KeyType.Optional)]
		public const string StmF = "/StmF";

		[KeyInfo("1.5", KeyType.Name | KeyType.Optional)]
		public const string StrF = "/StrF";

		[KeyInfo("1.6", KeyType.Name | KeyType.Optional)]
		public const string EFF = "/EFF";
	}

	internal PdfSecurityHandler(PdfDocument document)
		: base(document)
	{
	}

	internal PdfSecurityHandler(PdfDictionary dict)
		: base(dict)
	{
	}
}
