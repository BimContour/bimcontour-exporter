using System.IO;
using PdfSharp.Diagnostics;
using PdfSharp.Internal;
using PdfSharp.Pdf.Content.Objects;

namespace PdfSharp.Pdf.Content;

internal sealed class CParser
{
	private readonly CSequence _operands = new CSequence();

	private PdfPage _page;

	private readonly CLexer _lexer;

	public CSymbol Symbol => _lexer.Symbol;

	public CParser(PdfPage page)
	{
		_page = page;
		byte[] content = page.Contents.CreateSingleContent()?.Stream?.Value ?? NRT.ThrowOnNull<byte[]>();
		_lexer = new CLexer(content);
	}

	public CParser(byte[] content)
	{
		_lexer = new CLexer(content);
	}

	public CParser(MemoryStream content)
	{
		_lexer = new CLexer(content.ToArray());
	}

	public CParser(CLexer lexer)
	{
		_lexer = lexer;
	}

	public CSequence ReadContent()
	{
		CSequence cSequence = new CSequence();
		ParseObject(cSequence, CSymbol.Eof);
		return cSequence;
	}

	private void ParseObject(CSequence sequence, CSymbol stop)
	{
		CSymbol cSymbol;
		while ((cSymbol = ScanNextToken()) != CSymbol.Eof && cSymbol != stop)
		{
			switch (cSymbol)
			{
			case CSymbol.Integer:
			{
				CInteger value = new CInteger
				{
					Value = _lexer.TokenToInteger
				};
				_operands.Add(value);
				break;
			}
			case CSymbol.Real:
			{
				CReal value2 = new CReal
				{
					Value = _lexer.TokenToReal
				};
				_operands.Add(value2);
				break;
			}
			case CSymbol.String:
			case CSymbol.HexString:
			case CSymbol.UnicodeString:
			case CSymbol.UnicodeHexString:
			{
				CString value5 = new CString
				{
					Value = _lexer.Token,
					CStringType = CStringType.String
				};
				_operands.Add(value5);
				break;
			}
			case CSymbol.Dictionary:
			{
				CString value5 = new CString
				{
					Value = _lexer.Token,
					CStringType = CStringType.Dictionary
				};
				_operands.Add(value5);
				COperator value3 = CreateOperator(OpCodeName.Dictionary);
				sequence.Add(value3);
				break;
			}
			case CSymbol.Name:
			{
				CName value4 = new CName
				{
					Name = _lexer.Token
				};
				_operands.Add(value4);
				break;
			}
			case CSymbol.Operator:
			{
				COperator value3 = CreateOperator();
				sequence.Add(value3);
				break;
			}
			case CSymbol.BeginArray:
			{
				CArray cArray = new CArray();
				if (_operands.Count != 0)
				{
					ContentReaderDiagnostics.ThrowContentReaderException("Array within array...");
				}
				ParseObject(cArray, CSymbol.EndArray);
				cArray.Add(_operands);
				_operands.Clear();
				_operands.Add((CObject)cArray);
				break;
			}
			case CSymbol.EndArray:
				ContentReaderDiagnostics.HandleUnexpectedCharacter(']');
				break;
			}
		}
	}

	private COperator CreateOperator()
	{
		COperator op = OpCodes.OperatorFromName(_lexer.Token);
		return CreateOperator(op);
	}

	private COperator CreateOperator(OpCodeName nameop)
	{
		COperator op = OpCodes.OperatorFromName(nameop.ToString());
		return CreateOperator(op);
	}

	private COperator CreateOperator(COperator op)
	{
		if (op.OpCode.OpCodeName == OpCodeName.BI)
		{
			_lexer.ScanInlineImage();
		}
		op.Operands.Add(_operands);
		_operands.Clear();
		return op;
	}

	private CSymbol ScanNextToken()
	{
		return _lexer.ScanNextToken();
	}

	private CSymbol ScanNextToken(out string token)
	{
		CSymbol result = _lexer.ScanNextToken();
		token = _lexer.Token;
		return result;
	}

	private CSymbol ReadSymbol(CSymbol symbol)
	{
		CSymbol cSymbol = _lexer.ScanNextToken();
		if (symbol != cSymbol)
		{
			ContentReaderDiagnostics.ThrowContentReaderException(PSSR.UnexpectedToken(_lexer.Token));
		}
		return cSymbol;
	}
}
