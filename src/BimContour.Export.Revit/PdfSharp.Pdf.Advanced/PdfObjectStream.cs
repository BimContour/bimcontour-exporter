using System.Collections.Generic;
using System.IO;
using PdfSharp.Internal;
using PdfSharp.Pdf.IO;

namespace PdfSharp.Pdf.Advanced;

internal class PdfObjectStream : PdfDictionary
{
	public class Keys : PdfStream.Keys
	{
		[KeyInfo(KeyType.Name | KeyType.Required, FixedValue = "ObjStm")]
		public const string Type = "/Type";

		[KeyInfo(KeyType.Integer | KeyType.Required)]
		public const string N = "/N";

		[KeyInfo(KeyType.Integer | KeyType.Required)]
		public const string First = "/First";

		[KeyInfo(KeyType.Stream | KeyType.Optional)]
		public const string Extends = "/Extends";
	}

	private readonly int[][] _header;

	private Dictionary<PdfObjectID, long>? _objectOffsets;

	public PdfObjectStream(PdfDocument document)
		: base(document)
	{
	}

	internal PdfObjectStream(PdfDictionary dict, Parser documentParser)
		: base(dict)
	{
		int integer = Elements.GetInteger("/N");
		int integer2 = Elements.GetInteger("/First");
		Stream.TryUnfilter();
		Parser parser = new Parser(null, new MemoryStream(Stream.Value), documentParser);
		_header = parser.ReadObjectStreamHeader(integer, integer2);
	}

	internal void ReadReferences(PdfCrossReferenceTable xrefTable)
	{
		int num = _header.Length;
		_objectOffsets = new Dictionary<PdfObjectID, long>();
		for (int i = 0; i < num; i++)
		{
			int objectNumber = _header[i][0];
			int num2 = _header[i][1];
			PdfObjectID pdfObjectID = new PdfObjectID(objectNumber);
			PdfReference pdfReference = new PdfReference(pdfObjectID, -1L);
			_objectOffsets.Add(pdfObjectID, num2);
			if (!xrefTable.Contains(pdfReference.ObjectID))
			{
				xrefTable.Add(pdfReference);
			}
		}
	}

	internal bool TryGetObjectOffset(PdfObjectID pdfObjectID, out long offset, SuppressExceptions? suppressObjectOrderExceptions)
	{
		if (_objectOffsets == null)
		{
			SuppressExceptions.HandleError(suppressObjectOrderExceptions, () =>
			{
				throw _003C060d67eb_002D6b7c_002D4452_002D9a56_002D937aa72bb541_003ETH.InvalidOperationException_ReferencesOfObjectStreamNotYetRead();
			});
			offset = -1L;
			return false;
		}
		return _objectOffsets.TryGetValue(pdfObjectID, out offset);
	}
}
