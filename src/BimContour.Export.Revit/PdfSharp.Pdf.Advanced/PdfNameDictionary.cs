using System.IO;

namespace PdfSharp.Pdf.Advanced;

internal sealed class PdfNameDictionary : PdfDictionary
{
	internal sealed class Keys : KeysBase
	{
		[KeyInfo("1.2", KeyType.NameTree | KeyType.Optional)]
		public const string Dests = "/Dests";

		[KeyInfo("1.4", KeyType.NameTree | KeyType.Optional)]
		public const string EmbeddedFiles = "/EmbeddedFiles";
	}

	private PdfNameTreeNode? _dests;

	private PdfNameTreeNode? _embeddedFiles;

	public PdfNameDictionary(PdfDocument document)
		: base(document)
	{
	}

	internal PdfNameDictionary(PdfDictionary dictionary)
		: base(dictionary)
	{
	}

	internal void AddNamedDestination(string destinationName, int destinationPage, PdfNamedDestinationParameters parameters)
	{
		if (_dests == null)
		{
			_dests = new PdfNameTreeNode(isRoot: true);
			Owner.Internals.AddObject(_dests);
			Elements.SetReference("/Dests", _dests.Reference);
		}
		int num = destinationPage;
		if (num > Owner.PageCount)
		{
			num = Owner.PageCount;
		}
		num--;
		PdfPage pdfPage = Owner.Pages[num];
		PdfArray value = new PdfArray(Owner, new PdfLiteral("{0} 0 R {1}", pdfPage.ObjectNumber, parameters));
		_dests.AddName(destinationName, value);
	}

	internal void AddEmbeddedFile(string name, Stream stream)
	{
		if (_embeddedFiles == null)
		{
			_embeddedFiles = new PdfNameTreeNode(isRoot: true);
			Owner.Internals.AddObject(_embeddedFiles);
			Elements.SetReference("/EmbeddedFiles", _embeddedFiles.Reference);
		}
		PdfEmbeddedFileStream embeddedFileStream = new PdfEmbeddedFileStream(Owner, stream);
		PdfFileSpecification pdfFileSpecification = new PdfFileSpecification(Owner, embeddedFileStream, name);
		Owner.Internals.AddObject(pdfFileSpecification);
		_embeddedFiles.AddName(name, pdfFileSpecification.ReferenceNotNull);
	}
}
