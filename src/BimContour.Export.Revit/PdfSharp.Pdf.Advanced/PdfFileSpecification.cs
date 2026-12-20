namespace PdfSharp.Pdf.Advanced;

internal class PdfFileSpecification : PdfDictionary
{
	public class Keys : KeysBase
	{
		[KeyInfo(KeyType.Name | KeyType.Optional)]
		public const string Type = "/Type";

		[KeyInfo(KeyType.String | KeyType.Optional)]
		public const string F = "/F";

		[KeyInfo(KeyType.TextString | KeyType.Optional)]
		public const string UF = "/UF";

		[KeyInfo(KeyType.Dictionary | KeyType.Optional)]
		public const string EF = "/EF";
	}

	private readonly PdfEmbeddedFileStream _embeddedFileStream;

	private readonly string _name;

	public PdfFileSpecification(PdfDocument document, PdfEmbeddedFileStream embeddedFileStream, string name)
		: base(document)
	{
		_embeddedFileStream = embeddedFileStream;
		_name = name;
		Initialize();
	}

	private void Initialize()
	{
		Elements.SetName("/Type", "/Filespec");
		Elements.SetString("/F", _name);
		Elements.SetString("/UF", _name);
		PdfDictionary pdfDictionary = new PdfDictionary(Owner);
		Owner.Internals.AddObject(_embeddedFileStream);
		pdfDictionary.Elements.SetReference("/F", _embeddedFileStream.Reference);
		pdfDictionary.Elements.SetReference("/UF", _embeddedFileStream.Reference);
		Elements.SetObject("/EF", pdfDictionary);
	}
}
