using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Microsoft.Extensions.Logging;
using PdfSharp.Diagnostics;
using PdfSharp.Internal;
using PdfSharp.Logging;
using PdfSharp.Pdf.Advanced;

namespace PdfSharp.Pdf.IO;

internal sealed class Parser
{
	private struct ParserState
	{
		public long Position;

		public Symbol Symbol;
	}

	private readonly PdfDocument _document;

	private readonly PdfReaderOptions _options;

	private readonly Lexer _lexer;

	private readonly Dictionary<PdfObjectID, (PdfObjectStream ObjectStream, Parser Parser)> _objectStreamsWithParsers = new Dictionary<PdfObjectID, (PdfObjectStream, Parser)>();

	private readonly Parser _documentParser;

	private int _endStreamNotFoundCounter;

	private readonly ILogger _logger;

	public Symbol Symbol => _lexer.Symbol;

	public Parser(PdfDocument document, PdfReaderOptions options, ILogger? logger)
	{
		_document = document;
		_options = options;
		_lexer = document._lexer ?? throw new ArgumentNullException("document", "Lexer not defined.");
		_documentParser = this;
		_logger = logger ?? PdfSharpLogHost.PdfReadingLogger;
	}

	public Parser(PdfDocument? document, Stream objectStream, Parser documentParser)
	{
		_document = document;
		_options = documentParser._options;
		_lexer = new Lexer(objectStream, documentParser._logger);
		_documentParser = documentParser;
		_logger = documentParser._logger ?? PdfSharpLogHost.PdfReadingLogger;
	}

	public long MoveToObject(PdfObjectID objectID, SuppressExceptions? suppressObjectOrderExceptions)
	{
		long? position = _document.IrefTable[objectID]?.Position;
		if (!position.HasValue)
		{
			SuppressExceptions.HandleError(suppressObjectOrderExceptions, () =>
			{
				throw new AggregateException($"Invalid object ID {objectID}.");
			});
			return -1L;
		}
		if (position < 0)
		{
			SuppressExceptions.HandleError(suppressObjectOrderExceptions, () =>
			{
				throw new AggregateException($"Invalid position {position} for object ID {objectID}.");
			});
			return -1L;
		}
		return _lexer.Position = position.Value;
	}

	public PdfObjectID ReadObjectNumber(long position)
	{
		_lexer.Position = position;
		int objectNumber = ReadInteger();
		int generationNumber = ReadInteger();
		return new PdfObjectID(objectNumber, generationNumber);
	}

	private PdfObject ReadObjectInternal(PdfObject? pdfObject, PdfObjectID objectID, bool includeReferences, bool fromObjectStream, SuppressExceptions? suppressObjectOrderExceptions)
	{
		int objectNumber = objectID.ObjectNumber;
		int generationNumber = objectID.GenerationNumber;
		if (!fromObjectStream)
		{
			MoveToObject(objectID, suppressObjectOrderExceptions);
			if (SuppressExceptions.HasError(suppressObjectOrderExceptions))
			{
				return null;
			}
			objectNumber = ReadInteger();
			generationNumber = ReadInteger();
		}
		else
		{
			PdfReference pdfReference = _document.IrefTable[objectID];
			if (pdfReference != null)
			{
				if (pdfReference.Value != null)
				{
					PdfSharpLogHost.Logger.LogWarning("Another instance of object {iref} was found. Using previously encountered object instead.", pdfReference);
					return pdfReference.Value;
				}
				if (pdfReference.Position >= 0)
				{
					PdfSharpLogHost.Logger.LogWarning("Another instance of object {iref} was found. Keeping reference to previously encountered object.", pdfReference);
					return new PdfArray
					{
						Reference = pdfReference
					};
				}
			}
		}
		objectNumber = objectID.ObjectNumber;
		generationNumber = objectID.GenerationNumber;
		if (!fromObjectStream)
		{
			ReadSymbol(Symbol.Obj);
		}
		switch (ScanNextToken())
		{
		case Symbol.BeginArray:
		{
			PdfArray array = ((pdfObject != null) ? ((PdfArray)pdfObject) : new PdfArray(_document));
			pdfObject = ReadArray(array, includeReferences);
			pdfObject.SetObjectID(objectNumber, generationNumber);
			break;
		}
		case Symbol.BeginDictionary:
		{
			PdfDictionary dict = ((pdfObject != null) ? ((PdfDictionary)pdfObject) : new PdfDictionary(_document));
			pdfObject = ReadDictionary(dict, includeReferences);
			pdfObject.SetObjectID(objectNumber, generationNumber);
			break;
		}
		case Symbol.Null:
			pdfObject = new PdfNullObject(_document);
			pdfObject.SetObjectID(objectNumber, generationNumber);
			if (!fromObjectStream)
			{
				ReadSymbol(Symbol.EndObj);
			}
			return pdfObject;
		case Symbol.EndObj:
			pdfObject = new PdfNullObject(_document);
			pdfObject.SetObjectID(objectNumber, generationNumber);
			return pdfObject;
		case Symbol.Boolean:
			pdfObject = new PdfBooleanObject(_document, string.Compare(_lexer.Token, bool.TrueString, StringComparison.OrdinalIgnoreCase) == 0);
			pdfObject.SetObjectID(objectNumber, generationNumber);
			if (!fromObjectStream)
			{
				ReadSymbol(Symbol.EndObj);
			}
			return pdfObject;
		case Symbol.Integer:
			pdfObject = new PdfIntegerObject(_document, _lexer.TokenToInteger);
			pdfObject.SetObjectID(objectNumber, generationNumber);
			if (!fromObjectStream)
			{
				ReadSymbol(Symbol.EndObj);
			}
			return pdfObject;
		case Symbol.LongInteger:
			pdfObject = new PdfLongIntegerObject(_document, _lexer.TokenToLongInteger);
			pdfObject.SetObjectID(objectNumber, generationNumber);
			if (!fromObjectStream)
			{
				ReadSymbol(Symbol.EndObj);
			}
			return pdfObject;
		case Symbol.Real:
			pdfObject = new PdfRealObject(_document, _lexer.TokenToReal);
			pdfObject.SetObjectID(objectNumber, generationNumber);
			if (!fromObjectStream)
			{
				ReadSymbol(Symbol.EndObj);
			}
			return pdfObject;
		case Symbol.String:
		case Symbol.HexString:
			pdfObject = new PdfStringObject(_document, _lexer.Token);
			pdfObject.SetObjectID(objectNumber, generationNumber);
			if (!fromObjectStream)
			{
				ReadSymbol(Symbol.EndObj);
			}
			return pdfObject;
		case Symbol.Name:
			pdfObject = new PdfNameObject(_document, _lexer.Token);
			pdfObject.SetObjectID(objectNumber, generationNumber);
			if (!fromObjectStream)
			{
				ReadSymbol(Symbol.EndObj);
			}
			return pdfObject;
		case Symbol.Keyword:
			ParserDiagnostics.HandleUnexpectedToken(_lexer.Token, _lexer.DumpNeighborhoodOfPosition(-1L));
			break;
		default:
			ParserDiagnostics.HandleUnexpectedToken(_lexer.Token, _lexer.DumpNeighborhoodOfPosition(-1L));
			break;
		}
		Symbol symbol = ScanNextToken();
		if (symbol == Symbol.BeginStream)
		{
			if (!(pdfObject is PdfDictionary dict2))
			{
				throw new InvalidOperationException();
			}
			ReadDictionaryStream(dict2, suppressObjectOrderExceptions);
			if (SuppressExceptions.HasError(suppressObjectOrderExceptions))
			{
				return null;
			}
			symbol = ScanNextToken();
		}
		if (!fromObjectStream && symbol != Symbol.EndObj)
		{
			ParserDiagnostics.ThrowParserException(PSSR.UnexpectedToken(_lexer.Token));
		}
		return pdfObject ?? NRT.ThrowOnNull<PdfObject>();
	}

	private void ReadDictionaryStream(PdfDictionary dict, SuppressExceptions? suppressObjectOrderExceptions)
	{
		long num = _lexer.FindStreamStartPosition(dict.ObjectID);
		int streamLength = GetStreamLength(dict, suppressObjectOrderExceptions);
		if (SuppressExceptions.HasError(suppressObjectOrderExceptions))
		{
			return;
		}
		int num2 = 0;
		while (true)
		{
			PdfDictionary.PdfStream stream = new PdfDictionary.PdfStream(_lexer.ScanStream(num, streamLength), dict);
			dict.Stream = stream;
			if (TryReadEndStream(dict, num, ref streamLength, suppressObjectOrderExceptions) || SuppressExceptions.HasError(suppressObjectOrderExceptions))
			{
				break;
			}
			if (num2 != 0)
			{
				throw new InvalidOperationException("Should not happen. Correcting stream length failed twice. There may be a bug in DetermineStreamLength. Please send us your PDF file so that we can fix this (issues (at) pdfsharp.net).");
			}
			num2++;
			_lexer.Position = num;
		}
	}

	private int GetStreamLength(PdfDictionary dict, SuppressExceptions? suppressObjectOrderExceptions)
	{
		if (dict.Elements["/F"] != null)
		{
			throw new NotImplementedException("File streams are not yet implemented.");
		}
		PdfItem pdfItem = dict.Elements["/Length"];
		if (pdfItem is PdfInteger pdfInteger)
		{
			return pdfInteger.Value;
		}
		if (pdfItem is PdfReference pdfReference)
		{
			PdfObject pdfObject;
			if (pdfReference.Position == -1 && pdfReference.Value != null)
			{
				if (!(pdfReference.Value is PdfIntegerObject pdfIntegerObject))
				{
					SuppressExceptions.HandleError(suppressObjectOrderExceptions, () =>
					{
						throw _003C060d67eb_002D6b7c_002D4452_002D9a56_002D937aa72bb541_003ETH.ObjectNotAvailableException_CannotRetrieveStreamLength();
					});
					return -1;
				}
				pdfObject = pdfIntegerObject;
			}
			else
			{
				ParserState state = SaveState();
				try
				{
					pdfObject = ReadIndirectObject(pdfReference, suppressObjectOrderExceptions);
					if (SuppressExceptions.HasError(suppressObjectOrderExceptions))
					{
						return -1;
					}
				}
				catch (Exception innerException)
				{
					throw _003C060d67eb_002D6b7c_002D4452_002D9a56_002D937aa72bb541_003ETH.ObjectNotAvailableException_CannotRetrieveStreamLength(innerException);
				}
				RestoreState(state);
			}
			int value = ((PdfIntegerObject)pdfObject).Value;
			dict.Elements["/Length"] = new PdfInteger(value);
			return value;
		}
		PdfSharpLogHost.Logger.LogError("Object '{Object}' has no valid /Length entry. Try to determine stream length by looking for 'endstream'.", dict.ObjectID.ToString());
		long positionOfObjectBehind = _document.IrefTable.GetPositionOfObjectBehind(dict, _lexer.Position);
		long position = _lexer.Position;
		int searchLength = (int)((positionOfObjectBehind == -1) ? (_lexer.PdfLength - position) : (positionOfObjectBehind - position));
		int num = _lexer.DetermineStreamLength(position, searchLength, suppressObjectOrderExceptions);
		if (SuppressExceptions.HasError(suppressObjectOrderExceptions))
		{
			return -1;
		}
		PdfSharpLogHost.Logger.LogInformation("Determined stream length of object '{Object}' is {StreamLength}.", dict.ObjectID, num);
		dict.Elements["/Length"] = new PdfInteger(num);
		return num;
	}

	private bool TryReadEndStream(PdfDictionary dict, long streamStart, ref int streamLength, SuppressExceptions? suppressObjectOrderExceptions)
	{
		if (_lexer.TryScanEndStreamSymbol())
		{
			return true;
		}
		_endStreamNotFoundCounter++;
		PdfSharpLogHost.Logger.LogError("Failed to read 'endstream' in object '{ObjectID}' immediately behind the end of the stream. (counter: {Counter})", dict.ObjectID, _endStreamNotFoundCounter);
		int num = streamLength;
		streamLength = _lexer.DetermineStreamLength(streamStart, streamLength + 20, suppressObjectOrderExceptions);
		if (SuppressExceptions.HasError(suppressObjectOrderExceptions))
		{
			return false;
		}
		PdfSharpLogHost.Logger.LogInformation("Stream length of object '{ObjectID}' corrected from {OldLength} to {CorrectLength}.", dict.ObjectID, num, streamLength);
		dict.Elements["/Length"] = new PdfInteger(streamLength);
		return false;
	}

	public PdfArray ReadArray(PdfArray array, bool includeReferences)
	{
		if (array == null)
		{
			array = new PdfArray(_document);
		}
		List<PdfItem> list = ParseObject(Symbol.EndArray);
		int count = list.Count;
		for (int i = 0; i < count; i++)
		{
			PdfItem pdfItem = list[i];
			if (includeReferences && pdfItem is PdfReference iref)
			{
				pdfItem = _documentParser.ReadReference(iref, includeReferences: true);
			}
			array.Elements.Add(pdfItem);
		}
		return array;
	}

	internal PdfDictionary ReadDictionary(PdfDictionary? dict, bool includeReferences)
	{
		if (dict == null)
		{
			dict = new PdfDictionary(_document);
		}
		_ = dict.Meta;
		List<PdfItem> list = ParseObject(Symbol.EndDictionary);
		int count = list.Count;
		for (int i = 0; i < count; i += 2)
		{
			PdfItem pdfItem = list[i];
			if (!(pdfItem is PdfName))
			{
				ParserDiagnostics.ThrowParserException("Name expected.");
			}
			string key = pdfItem.ToString() ?? NRT.ThrowOnNull<string>();
			pdfItem = list[i + 1];
			if (includeReferences && pdfItem is PdfReference iref)
			{
				pdfItem = _documentParser.ReadReference(iref, includeReferences: true);
			}
			dict.Elements[key] = pdfItem;
		}
		return dict;
	}

	private List<PdfItem> ParseObject(Symbol stopSymbol)
	{
		List<PdfItem> list = new List<PdfItem>();
		Symbol symbol;
		while ((symbol = ScanNextToken(testForObjectReference: true)) != Symbol.Eof)
		{
			if (symbol == stopSymbol)
			{
				return list;
			}
			switch (symbol)
			{
			case Symbol.Null:
				list.Add(PdfNull.Value);
				break;
			case Symbol.Boolean:
				list.Add(new PdfBoolean(_lexer.TokenToBoolean));
				break;
			case Symbol.Integer:
				list.Add(new PdfInteger(_lexer.TokenToInteger));
				break;
			case Symbol.LongInteger:
				list.Add(new PdfLongInteger(_lexer.TokenToLongInteger));
				break;
			case Symbol.Real:
				list.Add(new PdfReal(_lexer.TokenToReal));
				break;
			case Symbol.String:
				list.Add(new PdfString(_lexer.Token, PdfStringFlags.RawEncoding));
				break;
			case Symbol.HexString:
				list.Add(new PdfString(_lexer.Token, PdfStringFlags.HexLiteral));
				break;
			case Symbol.Name:
				list.Add(new PdfName(_lexer.Token));
				break;
			case Symbol.ObjRef:
			{
				(int objectNumber, int generationNumber) tokenToObjectID = _lexer.TokenToObjectID;
				int item = tokenToObjectID.objectNumber;
				int item2 = tokenToObjectID.generationNumber;
				PdfObjectID objectID = new PdfObjectID(item, item2);
				PdfReference pdfReference = _document.IrefTable[objectID];
				if (pdfReference == null)
				{
					if (_document.IrefTable.IsUnderConstruction)
					{
						pdfReference = new PdfReference(objectID, 0L);
						list.Add(pdfReference);
					}
					else
					{
						list.Add(PdfNull.Value);
					}
				}
				else
				{
					list.Add(pdfReference);
				}
				break;
			}
			case Symbol.BeginArray:
			{
				PdfArray pdfArray = new PdfArray(_document);
				ReadArray(pdfArray, includeReferences: false);
				list.Add(pdfArray);
				break;
			}
			case Symbol.BeginDictionary:
			{
				PdfDictionary pdfDictionary = new PdfDictionary(_document);
				ReadDictionary(pdfDictionary, includeReferences: false);
				list.Add(pdfDictionary);
				break;
			}
			case Symbol.BeginStream:
				throw new NotImplementedException();
			default:
				ParserDiagnostics.HandleUnexpectedToken(_lexer.Token, _lexer.DumpNeighborhoodOfPosition(-1L));
				SkipCharsUntil(stopSymbol);
				return list;
			case Symbol.Comment:
			case Symbol.R:
				break;
			}
		}
		ParserDiagnostics.ThrowParserException("Unexpected end of file.");
		return list;
	}

	private Symbol ScanNextToken(bool testForObjectReference = false)
	{
		return _lexer.ScanNextToken(testForObjectReference);
	}

	private Symbol SkipCharsUntil(Symbol stop)
	{
		if (stop == Symbol.EndDictionary)
		{
			return SkipCharsUntil(">>", stop);
		}
		Symbol symbol;
		do
		{
			symbol = ScanNextToken();
		}
		while (symbol != stop && symbol != Symbol.Eof);
		return symbol;
	}

	private Symbol SkipCharsUntil(string text, Symbol stop)
	{
		int length = text.Length;
		int num = 0;
		char c;
		while ((c = _lexer.ScanNextChar(handleCRLF: true)) != '\uffff')
		{
			if (c == text[num])
			{
				if (num + 1 == length)
				{
					_lexer.ScanNextChar(handleCRLF: true);
					return stop;
				}
				num++;
			}
			else
			{
				num = 0;
			}
		}
		return Symbol.Eof;
	}

	private void ReadObjectID(PdfObject? obj)
	{
		int objectNumber = ReadInteger();
		int generationNumber = ReadInteger();
		ReadSymbol(Symbol.Obj);
		obj?.SetObjectID(objectNumber, generationNumber);
	}

	private PdfItem ReadReference(PdfReference iref, bool includeReferences)
	{
		throw new NotImplementedException("ReadReference");
	}

	private Symbol ReadSymbol(Symbol symbol)
	{
		Symbol symbol2 = ScanNextToken(symbol == Symbol.ObjRef);
		if (symbol != symbol2)
		{
			ParserDiagnostics.HandleUnexpectedToken(_lexer.Token, _lexer.DumpNeighborhoodOfPosition(-1L));
		}
		return symbol2;
	}

	private string ReadName()
	{
		if (ScanNextToken() != Symbol.Name)
		{
			ParserDiagnostics.HandleUnexpectedToken(_lexer.Token, _lexer.DumpNeighborhoodOfPosition(-1L));
		}
		return _lexer.Token;
	}

	private int ReadInteger()
	{
		Symbol symbol = _lexer.ScanNextToken(testForObjectReference: false);
		if (symbol == Symbol.Integer)
		{
			return _lexer.TokenToInteger;
		}
		_ = 4;
		if (symbol == Symbol.R)
		{
			long position = _lexer.Position;
			ReadObjectID(null);
			int result = ReadInteger();
			ReadSymbol(Symbol.EndObj);
			_lexer.Position = position;
			return result;
		}
		ParserDiagnostics.HandleUnexpectedToken(_lexer.Token, _lexer.DumpNeighborhoodOfPosition(-1L));
		return 0;
	}

	private long ReadSize()
	{
		Symbol symbol = _lexer.ScanNextToken(testForObjectReference: false);
		if ((uint)(symbol - 3) <= 1u)
		{
			return _lexer.TokenToLongInteger;
		}
		ParserDiagnostics.HandleUnexpectedToken(_lexer.Token, _lexer.DumpNeighborhoodOfPosition(-1L));
		return 0L;
	}

	internal PdfObject ReadIndirectObject(PdfReference pdfReference, SuppressExceptions? suppressObjectOrderExceptions, bool withoutDecrypting = false)
	{
		try
		{
			PdfObjectID objectID = pdfReference.ObjectID;
			PdfObject value = pdfReference.Value;
			if (value != null)
			{
				return value;
			}
			if (pdfReference.Position == -1)
			{
				value = ReadIndirectObjectFromObjectStreamInternal(objectID, suppressObjectOrderExceptions);
				if (SuppressExceptions.HasError(suppressObjectOrderExceptions))
				{
					return null;
				}
			}
			else
			{
				value = ReadObjectInternal(null, objectID, includeReferences: false, fromObjectStream: false, suppressObjectOrderExceptions);
				if (SuppressExceptions.HasError(suppressObjectOrderExceptions))
				{
					return null;
				}
				if (!withoutDecrypting)
				{
					_document.EffectiveSecurityHandler?.DecryptObject(value);
				}
			}
			_document.IrefTable.MaxObjectNumber = Math.Max(_document.IrefTable.MaxObjectNumber, objectID.ObjectNumber);
			return value;
		}
		catch (Exception ex)
		{
			PdfSharpLogHost.PdfReadingLogger.LogError(ex.Message);
			throw;
		}
	}

	private PdfObject ReadIndirectObjectFromObjectStreamInternal(PdfObjectID objectID, SuppressExceptions? suppressObjectOrderExceptions)
	{
		bool flag = true;
		List<PdfObjectStream> list = new List<PdfObjectStream>();
		while (flag)
		{
			foreach (var value in _objectStreamsWithParsers.Values)
			{
				var (pdfObjectStream, _) = value;
				if (list.Contains(pdfObjectStream))
				{
					continue;
				}
				list.Add(pdfObjectStream);
				if (pdfObjectStream.TryGetObjectOffset(objectID, out var offset, suppressObjectOrderExceptions))
				{
					if (SuppressExceptions.HasError(suppressObjectOrderExceptions))
					{
						return null;
					}
					Parser item = value.Parser;
					item._lexer.Position = offset;
					PdfObject result = item.ReadObjectInternal(null, objectID, includeReferences: false, fromObjectStream: true, suppressObjectOrderExceptions);
					if (SuppressExceptions.HasError(suppressObjectOrderExceptions))
					{
						return null;
					}
					return result;
				}
			}
			PdfSharpLogHost.PdfReadingLogger.LogWarning($"Reading indirect object with ID {objectID} from ObjectStream will be retried.");
			int count = _objectStreamsWithParsers.Count;
			ReadAllObjectStreamsAndTheirReferences();
			flag = _objectStreamsWithParsers.Count > count;
		}
		PdfSharpLogHost.PdfReadingLogger.LogError($"Reading indirect object with ID {objectID} from ObjectStream finally failed.");
		throw _003C060d67eb_002D6b7c_002D4452_002D9a56_002D937aa72bb541_003ETH.PdfReaderException_ObjectCouldNotBeFoundInObjectStreams();
	}

	internal void ReadAllIndirectObjects()
	{
		PdfReference[] allReferences = _document.IrefTable.AllReferences;
		foreach (PdfReference pdfReference in allReferences)
		{
			if (pdfReference.Value == null)
			{
				ReadIndirectObject(pdfReference, null).Reference = pdfReference;
			}
		}
	}

	private List<PdfObjectID> LoadObjectStreamIDs(PdfReference[] pdfReferences)
	{
		List<PdfCrossReferenceStream> list = pdfReferences.Select((PdfReference x) => x.Value).OfType<PdfCrossReferenceStream>().ToList();
		list.Sort((PdfCrossReferenceStream a, PdfCrossReferenceStream b) => (int)((b.Reference?.Position ?? 0) - (a.Reference?.Position ?? 0)));
		HashSet<int> hashSet = new HashSet<int>();
		foreach (PdfCrossReferenceStream item in list)
		{
			foreach (PdfCrossReferenceStream.CrossReferenceStreamEntry item2 in item.Entries.Where((PdfCrossReferenceStream.CrossReferenceStreamEntry x) => x.Type == 2))
			{
				int field = (int)item2.Field2;
				hashSet.Add(field);
			}
		}
		return hashSet.Select((int x) => new PdfObjectID(x)).ToList();
	}

	internal void ReadAllObjectStreamsAndTheirReferences()
	{
		PdfReference[] allReferences = _document.IrefTable.AllReferences;
		List<PdfObjectID> list = LoadObjectStreamIDs(allReferences);
		List<PdfObjectID> list2 = new List<PdfObjectID>();
		bool flag = true;
		while ((list.Count > 0) & flag)
		{
			flag = false;
			foreach (PdfObjectID item2 in list)
			{
				if (!_objectStreamsWithParsers.ContainsKey(item2))
				{
					PdfReference pdfReference = null;
					pdfReference = _document.IrefTable[item2];
					SuppressExceptions suppressExceptions = new SuppressExceptions();
					PdfObjectStream pdfObjectStream = ReadObjectStream(pdfReference, suppressExceptions);
					if (SuppressExceptions.HasError(suppressExceptions))
					{
						pdfReference?.SetObject(null);
						list2.Add(item2);
						PdfSharpLogHost.PdfReadingLogger.LogWarning($"Loading ObjectStream with ID {item2} will be retried.");
					}
					else
					{
						Parser item = new Parser(_document, new MemoryStream(pdfObjectStream.Stream.Value), _documentParser);
						_objectStreamsWithParsers.Add(item2, (pdfObjectStream, item));
						pdfObjectStream.ReadReferences(_document.IrefTable);
						flag = true;
					}
				}
			}
			list = list2;
			list2 = new List<PdfObjectID>();
		}
		if (list.Any())
		{
			PdfSharpLogHost.PdfReadingLogger.LogError("Loading ObjectStreams with IDs " + string.Join(", ", list) + " finally failed.");
			throw new ObjectNotAvailableException("Could not load the ObjectStreams with the following ObjectNumbers: " + string.Join(", ", list) + ". Perhaps there is a cyclic reference between ObjectStreams, whose stream lengths are saved in an object inside the other ObjectStream.");
		}
	}

	private PdfObjectStream ReadObjectStream(PdfReference reference, SuppressExceptions? suppressObjectOrderExceptions)
	{
		if (reference.Value == null)
		{
			ReadIndirectObject(reference, suppressObjectOrderExceptions);
			if (SuppressExceptions.HasError(suppressObjectOrderExceptions))
			{
				return null;
			}
		}
		PdfObjectStream pdfObjectStream = reference.Value as PdfObjectStream;
		if (pdfObjectStream == null)
		{
			pdfObjectStream = new PdfObjectStream((PdfDictionary)reference.Value, _documentParser);
		}
		if (pdfObjectStream == null)
		{
			throw new Exception("Something went wrong here.");
		}
		return pdfObjectStream;
	}

	internal int[][] ReadObjectStreamHeader(int n, int first)
	{
		int[][] array = new int[n][];
		for (int i = 0; i < n; i++)
		{
			int num = ReadInteger();
			int num2 = ReadInteger() + first;
			array[i] = new int[2] { num, num2 };
		}
		return array;
	}

	internal PdfTrailer ReadTrailer()
	{
		long pdfLength = _lexer.PdfLength;
		int num;
		if (pdfLength < 1030)
		{
			num = _lexer.ScanRawString(pdfLength - 31, 30).LastIndexOf("startxref", StringComparison.Ordinal);
			_lexer.Position = pdfLength - 31 + num;
		}
		else
		{
			num = _lexer.ScanRawString(pdfLength - 1031, 1030).LastIndexOf("startxref", StringComparison.Ordinal);
			_lexer.Position = pdfLength - 1031 + num;
		}
		if (num == -1)
		{
			PdfSharpLogHost.Logger.LogError("Cannot find 'startxref' within the last 1024 bytes of the PDF file.");
			if (pdfLength > int.MaxValue)
			{
				throw new NotImplementedException("Reading >2GiB files with a 'startxref' in the middle not implemented.");
			}
			num = _lexer.ScanRawString(0L, (int)pdfLength).LastIndexOf("startxref", StringComparison.Ordinal);
			if (num == -1)
			{
				throw new Exception("The StartXRef table could not be found, the file cannot be opened.");
			}
			_lexer.Position = num;
		}
		ReadSymbol(Symbol.StartXRef);
		_lexer.Position = ReadSize();
		PdfTrailer pdfTrailer = null;
		while (true)
		{
			PdfTrailer pdfTrailer2 = ReadXRefTableAndTrailer(_document.IrefTable);
			if (_document.Trailer == null)
			{
				_document.Trailer = pdfTrailer2 ?? NRT.ThrowOnNull<PdfTrailer>();
			}
			if (pdfTrailer != null)
			{
				pdfTrailer.PreviousTrailer = pdfTrailer2;
			}
			int num2 = pdfTrailer2?.Elements.GetInteger("/Prev") ?? 0;
			if (num2 == 0)
			{
				break;
			}
			_lexer.Position = num2;
			pdfTrailer = pdfTrailer2;
		}
		return _document.Trailer;
	}

	private PdfTrailer? ReadXRefTableAndTrailer(PdfCrossReferenceTable xrefTable)
	{
		switch (ScanNextToken())
		{
		case Symbol.XRef:
			while (true)
			{
				switch (ScanNextToken())
				{
				case Symbol.Integer:
				{
					int tokenToInteger = _lexer.TokenToInteger;
					int num = ReadInteger();
					for (int i = tokenToInteger; i < tokenToInteger + num; i++)
					{
						long num2 = ReadSize();
						int num3 = ReadInteger();
						ReadSymbol(Symbol.Keyword);
						string token = _lexer.Token;
						if (i != 0 && !(token != "n"))
						{
							int objectNumber = i;
							if (!CheckXRefTableEntry(num2, i, num3, out var idChecked, out var generationChecked))
							{
								objectNumber = ((num3 != generationChecked || i != idChecked + 1) ? idChecked : idChecked);
								string message = FormattableString.Invariant($"Object ID mismatch: Object at position {num2} has ID '{i}' according to xref table and ID '{idChecked}' at its position of file.");
								PdfSharpLogHost.Logger.LogError(message);
							}
							PdfObjectID objectID = new PdfObjectID(objectNumber, num3);
							if (!xrefTable.Contains(objectID))
							{
								xrefTable.Add(new PdfReference(objectID, num2));
							}
						}
					}
					break;
				}
				case Symbol.Trailer:
				{
					ReadSymbol(Symbol.BeginDictionary);
					PdfTrailer pdfTrailer = new PdfTrailer(_document);
					ReadDictionary(pdfTrailer, includeReferences: false);
					return pdfTrailer;
				}
				default:
					ParserDiagnostics.HandleUnexpectedToken(_lexer.Token, _lexer.DumpNeighborhoodOfPosition(-1L));
					break;
				}
			}
		case Symbol.Integer:
			return ReadXRefStream(xrefTable);
		default:
			return null;
		}
	}

	private bool CheckXRefTableEntry(long position, int id, int generation, out int idChecked, out int generationChecked)
	{
		long position2 = _lexer.Position;
		idChecked = -1;
		generationChecked = -1;
		try
		{
			_lexer.Position = position;
			idChecked = ReadInteger();
			generationChecked = ReadInteger();
			if (_lexer.ScanNextToken(testForObjectReference: false) != Symbol.Obj)
			{
				ParserDiagnostics.ThrowParserException(FormattableString.Invariant($"Invalid entry in XRef table, ID={id} {generation} at position={position}"));
			}
			if (id != idChecked || generation != generationChecked)
			{
				return false;
			}
		}
		catch (PdfReaderException)
		{
			throw;
		}
		catch (Exception innerException)
		{
			ParserDiagnostics.ThrowParserException("Invalid entry in XRef table, ID=" + id + ", Generation=" + generation + ", Position=" + position, innerException);
		}
		finally
		{
			_lexer.Position = position2;
		}
		return true;
	}

	private PdfTrailer ReadXRefStream(PdfCrossReferenceTable xrefTable)
	{
		long position = _lexer.Position - _lexer.Token.Length;
		int tokenToInteger = _lexer.TokenToInteger;
		int num = ReadInteger();
		if (num != 0)
		{
			PdfSharpLogHost.Logger.LogError($"Generation number of object '{tokenToInteger} {num}' which is cross-reference stream shall not be other than zero.");
		}
		ReadSymbol(Symbol.Obj);
		ReadSymbol(Symbol.BeginDictionary);
		PdfObjectID objectID = new PdfObjectID(tokenToInteger, num);
		PdfCrossReferenceStream pdfCrossReferenceStream = new PdfCrossReferenceStream(_document);
		ReadDictionary(pdfCrossReferenceStream, includeReferences: false);
		ReadSymbol(Symbol.BeginStream);
		ReadDictionaryStream(pdfCrossReferenceStream, null);
		PdfReference iref = new PdfReference(pdfCrossReferenceStream)
		{
			ObjectID = objectID,
			Value = pdfCrossReferenceStream,
			Position = position
		};
		xrefTable.Add(iref);
		byte[] unfilteredValue = pdfCrossReferenceStream.Stream.UnfilteredValue;
		int integer = pdfCrossReferenceStream.Elements.GetInteger("/Size");
		PdfArray pdfArray = pdfCrossReferenceStream.Elements.GetValue("/Index") as PdfArray;
		pdfCrossReferenceStream.Elements.GetInteger("/Prev");
		PdfArray pdfArray2 = (PdfArray)pdfCrossReferenceStream.Elements.GetValue("/W");
		int[][] array = null;
		int num2 = 0;
		int num3;
		if (pdfArray == null)
		{
			num3 = 1;
			array = new int[num3][];
			array[0] = new int[2] { 0, integer };
			num2 = integer;
		}
		else
		{
			num3 = pdfArray.Elements.Count / 2;
			array = new int[num3][];
			for (int i = 0; i < num3; i++)
			{
				array[i] = new int[2]
				{
					pdfArray.Elements.GetInteger(2 * i),
					pdfArray.Elements.GetInteger(2 * i + 1)
				};
				num2 += array[i][1];
			}
		}
		int[] array2 = new int[3]
		{
			pdfArray2.Elements.GetInteger(0),
			pdfArray2.Elements.GetInteger(1),
			pdfArray2.Elements.GetInteger(2)
		};
		int num4 = StreamHelper.WSize(array2);
		int num5 = -1;
		for (int j = 0; j < num3; j++)
		{
			int num6 = array[j][1];
			for (int k = 0; k < num6; k++)
			{
				num5++;
				PdfCrossReferenceStream.CrossReferenceStreamEntry item = new PdfCrossReferenceStream.CrossReferenceStreamEntry
				{
					Type = StreamHelper.ReadBytes(unfilteredValue, num5 * num4, array2[0]),
					Field2 = StreamHelper.ReadBytes(unfilteredValue, num5 * num4 + array2[0], array2[1]),
					Field3 = StreamHelper.ReadBytes(unfilteredValue, num5 * num4 + array2[0] + array2[1], array2[2])
				};
				pdfCrossReferenceStream.Entries.Add(item);
				switch (item.Type)
				{
				case 1u:
				{
					long position2 = item.Field2;
					objectID = ReadObjectNumber(position2);
					if (!xrefTable.Contains(objectID))
					{
						xrefTable.Add(new PdfReference(objectID, position2));
					}
					break;
				}
				}
			}
		}
		return pdfCrossReferenceStream;
	}

	internal static DateTime ParseDateTime(string date, DateTime errorValue)
	{
		DateTime dateTime = errorValue;
		try
		{
			if (date.StartsWith("D:", StringComparison.Ordinal))
			{
				int length = date.Length;
				int year = 0;
				int val = 0;
				int day = 0;
				int hour = 0;
				int minute = 0;
				int second = 0;
				int hours = 0;
				int minutes = 0;
				char c = 'Z';
				if (length >= 10)
				{
					year = int.Parse(date.Substring(2, 4));
					val = int.Parse(date.Substring(6, 2));
					day = int.Parse(date.Substring(8, 2));
					if (length >= 16)
					{
						hour = int.Parse(date.Substring(10, 2));
						minute = int.Parse(date.Substring(12, 2));
						second = int.Parse(date.Substring(14, 2));
						if (length >= 23 && (c = date[16]) != 'Z')
						{
							hours = int.Parse(date.Substring(17, 2));
							minutes = int.Parse(date.Substring(20, 2));
						}
					}
				}
				val = Math.Min(Math.Max(val, 1), 12);
				dateTime = new DateTime(year, val, day, hour, minute, second);
				if (c != 'Z')
				{
					TimeSpan value = new TimeSpan(hours, minutes, 0);
					dateTime = ((c != '-') ? dateTime.Subtract(value) : dateTime.Add(value));
				}
				dateTime = DateTime.SpecifyKind(dateTime, DateTimeKind.Utc);
			}
			else
			{
				dateTime = DateTime.Parse(date, CultureInfo.InvariantCulture);
			}
		}
		catch (Exception)
		{
		}
		return dateTime;
	}

	private ParserState SaveState()
	{
		return new ParserState
		{
			Position = _lexer.Position,
			Symbol = _lexer.Symbol
		};
	}

	private void RestoreState(ParserState state)
	{
		_lexer.Position = state.Position;
		_lexer.Symbol = state.Symbol;
	}
}
