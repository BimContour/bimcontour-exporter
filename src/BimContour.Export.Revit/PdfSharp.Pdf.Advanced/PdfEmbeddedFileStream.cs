using System;
using System.IO;

namespace PdfSharp.Pdf.Advanced;

internal class PdfEmbeddedFileStream : PdfDictionary
{
	public class Keys : PdfStream.Keys
	{
		[KeyInfo(KeyType.Name | KeyType.Optional)]
		public const string Type = "/Type";

		[KeyInfo(KeyType.Name | KeyType.Optional)]
		public const string Subtype = "/Subtype";

		[KeyInfo(KeyType.Dictionary | KeyType.Optional)]
		public const string Params = "/Params";
	}

	private readonly byte[] _data;

	private const string TypeValue = "/EmbeddedFile";

	public PdfEmbeddedFileStream(PdfDocument document, Stream stream)
		: base(document)
	{
		_data = new byte[stream.Length];
		using (stream)
		{
			stream.Read(_data, 0, (int)stream.Length);
		}
		Initialize();
	}

	private void Initialize()
	{
		Elements.SetName("/Type", "/EmbeddedFile");
		Elements.SetInteger("/Length", _data.Length);
		PdfDictionary pdfDictionary = new PdfDictionary(_document);
		pdfDictionary.Elements.SetInteger("/Size", _data.Length);
		DateTime now = DateTime.Now;
		pdfDictionary.Elements.SetDateTime("/CreationDate", now);
		pdfDictionary.Elements.SetDateTime("/ModDate", now);
		Elements.SetObject("/Params", pdfDictionary);
		Stream = new PdfStream(_data, this);
	}

	public static bool IsEmbeddedFile(PdfDictionary dictionary)
	{
		return dictionary.Elements.GetName("/Type") == "/EmbeddedFile";
	}
}
