using System;
using System.Globalization;
using System.IO;
using System.Text;
using Microsoft.Extensions.Logging;
using PdfSharp.Internal;
using PdfSharp.Logging;
using PdfSharp.Pdf.Internal;

namespace PdfSharp.Pdf.IO;

internal class Lexer
{
	private static readonly double[] PowersOf10 = new double[11]
	{
		1.0, 10.0, 100.0, 1000.0, 10000.0, 100000.0, 1000000.0, 10000000.0, 100000000.0, 1000000000.0,
		10000000000.0
	};

	private readonly long _pdfLength;

	private long _idxChar;

	private char _currChar;

	private char _nextChar;

	private readonly StringBuilder _token = new StringBuilder();

	private long _tokenAsLong;

	private double _tokenAsReal;

	private (int, int) _tokenAsObjectID;

	private readonly Stream _pdfStream;

	private ILogger _logger;

	public long Position
	{
		get
		{
			return _idxChar;
		}
		set
		{
			_idxChar = value;
			_pdfStream.Position = value;
			_currChar = (char)_pdfStream.ReadByte();
			_nextChar = (char)_pdfStream.ReadByte();
			ClearToken();
		}
	}

	public Symbol Symbol { get; set; }

	public string Token => _token.ToString();

	public bool TokenToBoolean => _token[0] == 't';

	public int TokenToInteger => (int)_tokenAsLong;

	public long TokenToLongInteger => _tokenAsLong;

	public double TokenToReal
	{
		get
		{
			if (double.IsNaN(_tokenAsReal))
			{
				_tokenAsReal = _tokenAsLong;
			}
			return _tokenAsReal;
		}
	}

	public (int objectNumber, int generationNumber) TokenToObjectID => _tokenAsObjectID;

	public long PdfLength => _pdfLength;

	public Lexer(Stream pdfInputStream, ILogger? logger)
	{
		_pdfStream = pdfInputStream;
		_pdfLength = _pdfStream.Length;
		_idxChar = 0L;
		Position = 0L;
		_logger = logger ?? PdfSharpLogHost.PdfReadingLogger;
	}

	public Symbol ScanNextToken(bool testForObjectReference)
	{
		char c;
		while (true)
		{
			ClearToken();
			c = MoveToNonWhiteSpace();
			switch (c)
			{
			case '%':
				goto IL_00a8;
			case '/':
				return Symbol = ScanName();
			case '+':
			case '-':
				return Symbol = ScanNumber(testForObjectReference: false);
			case '(':
				return Symbol = ScanStringLiteral();
			case '[':
				ScanNextChar(handleCRLF: true);
				return Symbol = Symbol.BeginArray;
			case ']':
				ScanNextChar(handleCRLF: true);
				return Symbol = Symbol.EndArray;
			case '<':
				if (_nextChar == '<')
				{
					ScanNextChar(handleCRLF: true);
					ScanNextChar(handleCRLF: true);
					return Symbol = Symbol.BeginDictionary;
				}
				return Symbol = ScanHexadecimalString();
			case '>':
				if (_nextChar == '>')
				{
					ScanNextChar(handleCRLF: true);
					ScanNextChar(handleCRLF: true);
					return Symbol = Symbol.EndDictionary;
				}
				c = _nextChar;
				break;
			case '0':
			case '1':
			case '2':
			case '3':
			case '4':
			case '5':
			case '6':
			case '7':
			case '8':
			case '9':
				Symbol = ScanNumber(testForObjectReference);
				return Symbol;
			case '.':
				Symbol = ScanNumber(testForObjectReference: false);
				return Symbol;
			case 'a':
			case 'b':
			case 'c':
			case 'd':
			case 'e':
			case 'f':
			case 'g':
			case 'h':
			case 'i':
			case 'j':
			case 'k':
			case 'l':
			case 'm':
			case 'n':
			case 'o':
			case 'p':
			case 'q':
			case 'r':
			case 's':
			case 't':
			case 'u':
			case 'v':
			case 'w':
			case 'x':
			case 'y':
			case 'z':
				return Symbol = ScanKeyword();
			case 'R':
				ScanNextChar(handleCRLF: true);
				return Symbol = Symbol.R;
			case '\uffff':
				return Symbol = Symbol.Eof;
			}
			break;
			IL_00a8:
			ScanComment();
		}
		ParserDiagnostics.HandleUnexpectedCharacter(c, DumpNeighborhoodOfPosition(-1L));
		return Symbol = Symbol.None;
	}

	public string RandomReadRawString(long position, int length)
	{
		long position2 = _pdfStream.Position;
		string result = ScanRawString(position, length);
		_pdfStream.Position = position2;
		return result;
	}

	public Symbol ScanComment()
	{
		ClearToken();
		char c;
		do
		{
			c = AppendAndScanNextChar();
		}
		while ((c != '\n' && c != '\uffff') || 1 == 0);
		if (_token.ToString().StartsWith("%%EOF", StringComparison.Ordinal))
		{
			return Symbol.Eof;
		}
		return Symbol = Symbol.Comment;
	}

	public Symbol ScanName()
	{
		ClearToken();
		while (true)
		{
			char c = AppendAndScanNextChar();
			if (IsWhiteSpace(c) || IsDelimiter(c))
			{
				break;
			}
			switch (c)
			{
			default:
				continue;
			case '#':
			{
				ScanNextChar(handleCRLF: true);
				int num;
				switch (_currChar)
				{
				case '0':
				case '1':
				case '2':
				case '3':
				case '4':
				case '5':
				case '6':
				case '7':
				case '8':
				case '9':
					num = _currChar - 48;
					break;
				case 'A':
				case 'B':
				case 'C':
				case 'D':
				case 'E':
				case 'F':
					num = _currChar - 55;
					break;
				case 'a':
				case 'b':
				case 'c':
				case 'd':
				case 'e':
				case 'f':
					num = _currChar - 87;
					break;
				default:
					num = LogError(_currChar);
					break;
				}
				int num2 = num << 4;
				int num3;
				switch (_nextChar)
				{
				case '0':
				case '1':
				case '2':
				case '3':
				case '4':
				case '5':
				case '6':
				case '7':
				case '8':
				case '9':
					num3 = _nextChar - 48;
					break;
				case 'A':
				case 'B':
				case 'C':
				case 'D':
				case 'E':
				case 'F':
					num3 = _nextChar - 55;
					break;
				case 'a':
				case 'b':
				case 'c':
				case 'd':
				case 'e':
				case 'f':
					num3 = _nextChar - 87;
					break;
				default:
					num3 = LogError(_nextChar);
					break;
				}
				int num4 = num2 + num3;
				ScanNextChar(handleCRLF: true);
				_currChar = (char)num4;
				continue;
			}
			case '\uffff':
				break;
			}
			break;
		}
		string token = Token;
		for (int i = 0; i < token.Length; i++)
		{
			if ((token[i] & 0xC0) == 192)
			{
				int length = token.Length;
				byte[] array = new byte[length];
				for (int j = 0; j < length; j++)
				{
					array[j] = (byte)token[j];
				}
				string value = Encoding.UTF8.GetString(array);
				_token.Clear();
				_token.Append(value);
				break;
			}
		}
		return Symbol = Symbol.Name;
		static char LogError(char ch)
		{
			PdfSharpLogHost.Logger.LogError("Illegal character {char} in hex string.", ch);
			return '\0';
		}
	}

	public Symbol ScanNumber(bool testForObjectReference)
	{
		long num = 0L;
		int num2 = 0;
		int num3 = 0;
		bool flag = false;
		bool flag2 = false;
		char c = _currChar;
		if (testForObjectReference && (c < '0' || c > '9'))
		{
			testForObjectReference = false;
		}
		ClearToken();
		if ((c == '+' || c == '-') ? true : false)
		{
			if (c == '-')
			{
				flag2 = true;
			}
			_token.Append(c);
			c = ScanNextChar(handleCRLF: true);
			bool flag3;
			switch (c)
			{
			case '.':
			case '0':
			case '1':
			case '2':
			case '3':
			case '4':
			case '5':
			case '6':
			case '7':
			case '8':
			case '9':
				flag3 = true;
				break;
			default:
				flag3 = false;
				break;
			}
			if (!flag3)
			{
				PdfSharpLogHost.Logger.LogError("+/- not followed by a number.");
			}
		}
		while (true)
		{
			if (c >= '0' && c <= '9')
			{
				_token.Append(c);
				num2++;
				if (num3 < 10 && num2 <= 18)
				{
					num = 10 * num + c - 48;
				}
				if (flag)
				{
					num3++;
				}
			}
			else
			{
				if (c != '.')
				{
					break;
				}
				if (flag)
				{
					ContentReaderDiagnostics.ThrowContentReaderException("More than one period in number.");
				}
				flag = true;
				_token.Append(c);
			}
			c = ScanNextChar(handleCRLF: true);
		}
		if (testForObjectReference && !flag && num2 <= 7 && _currChar == ' ')
		{
			int num4 = TryReadReference();
			if (num4 >= 0)
			{
				_tokenAsObjectID = ((int)num, num4);
				return Symbol.ObjRef;
			}
		}
		if (num2 > 18 || num3 > 10)
		{
			_tokenAsReal = double.Parse(_token.ToString(), CultureInfo.InvariantCulture);
			return Symbol.Real;
		}
		if (flag2)
		{
			num = -num;
		}
		if (flag)
		{
			if (num3 > 0)
			{
				_tokenAsReal = (double)num / PowersOf10[num3];
			}
			else
			{
				_tokenAsReal = num;
				_tokenAsLong = num;
			}
			return Symbol.Real;
		}
		_tokenAsLong = num;
		_tokenAsReal = double.NaN;
		if (num >= int.MinValue && num < int.MaxValue)
		{
			return Symbol.Integer;
		}
		return Symbol.LongInteger;
		int TryReadReference()
		{
			long position = Position;
			string value = _token.ToString();
			if (_currChar == ' ')
			{
				while (_currChar == ' ')
				{
					ScanNextChar(handleCRLF: true);
				}
				char currChar = _currChar;
				if (currChar >= '0' && currChar <= '9')
				{
					int num5 = _currChar - 48;
					ScanNextChar(handleCRLF: true);
					int num6 = 1;
					while (true)
					{
						currChar = _currChar;
						if (currChar < '0' || currChar > '9')
						{
							if (_currChar != ' ')
							{
								break;
							}
							while (_currChar == ' ')
							{
								ScanNextChar(handleCRLF: true);
							}
							if (_currChar != 'R')
							{
								break;
							}
							ScanNextChar(handleCRLF: true);
							return num5;
						}
						if (++num6 > 5)
						{
							break;
						}
						num5 = num5 * 10 + _currChar - 48;
						ScanNextChar(handleCRLF: true);
					}
				}
			}
			Position = position;
			_token.Append(value);
			return -1;
		}
	}

	public Symbol ScanKeyword()
	{
		ClearToken();
		char c = _currChar;
		while (char.IsLetter(c))
		{
			_token.Append(c);
			c = ScanNextChar(handleCRLF: false);
		}
		return _token.ToString() switch
		{
			"obj" => Symbol = Symbol.Obj, 
			"endobj" => Symbol = Symbol.EndObj, 
			"null" => Symbol = Symbol.Null, 
			"true" => Symbol = Symbol.Boolean, 
			"false" => Symbol = Symbol.Boolean, 
			"R" => Symbol = Symbol.R, 
			"stream" => Symbol = Symbol.BeginStream, 
			"endstream" => Symbol = Symbol.EndStream, 
			"xref" => Symbol = Symbol.XRef, 
			"trailer" => Symbol = Symbol.Trailer, 
			"startxref" => Symbol = Symbol.StartXRef, 
			_ => Symbol = Symbol.Keyword, 
		};
	}

	public Symbol ScanStringLiteral()
	{
		ClearToken();
		int num = 0;
		while (true)
		{
			char c = ScanNextChar(handleCRLF: true);
			while (true)
			{
				if (c != '\uffff')
				{
					if (c != '(')
					{
						if (c != ')')
						{
							if (c == '\\')
							{
								c = ScanNextChar(handleCRLF: true);
								if ((uint)c <= 41u)
								{
									if ((uint)c <= 13u)
									{
										if (c != '\n' && c != '\r')
										{
											goto IL_00e6;
										}
										c = ScanNextChar(handleCRLF: true);
										continue;
									}
									if (c != ' ')
									{
										if (c != '(')
										{
											if (c != ')')
											{
												goto IL_00e6;
											}
											c = ')';
										}
										else
										{
											c = '(';
										}
									}
									else
									{
										c = ' ';
									}
								}
								else if ((uint)c <= 102u)
								{
									if (c != '\\')
									{
										if (c != 'b')
										{
											if (c != 'f')
											{
												goto IL_00e6;
											}
											c = '\f';
										}
										else
										{
											c = '\b';
										}
									}
									else
									{
										c = '\\';
									}
								}
								else if (c != 'n')
								{
									if (c != 'r')
									{
										if (c != 't')
										{
											goto IL_00e6;
										}
										c = '\t';
									}
									else
									{
										c = '\r';
									}
								}
								else
								{
									c = '\n';
								}
							}
						}
						else
						{
							if (num == 0)
							{
								ScanNextChar(handleCRLF: false);
								goto IL_016a;
							}
							num--;
						}
					}
					else
					{
						num++;
					}
					goto IL_014a;
				}
				goto IL_016a;
				IL_014a:
				_token.Append(c);
				c = ScanNextChar(handleCRLF: true);
				continue;
				IL_016a:
				return Symbol = Symbol.String;
				IL_00e6:
				if (c < '0' || c > '7')
				{
					break;
				}
				int num2 = c - 48;
				char nextChar = _nextChar;
				if (nextChar >= '0' && nextChar <= '7')
				{
					c = ScanNextChar(handleCRLF: true);
					num2 = num2 * 8 + c - 48;
					nextChar = _nextChar;
					if (nextChar >= '0' && nextChar <= '7')
					{
						c = ScanNextChar(handleCRLF: true);
						num2 = num2 * 8 + c - 48;
					}
				}
				_ = 256;
				c = (char)num2;
				goto IL_014a;
			}
		}
	}

	public Symbol ScanHexadecimalString()
	{
		ClearToken();
		ScanNextChar(handleCRLF: true);
		while (true)
		{
			MoveToNonWhiteSpace();
			if (_currChar == '>')
			{
				ScanNextChar(handleCRLF: true);
				break;
			}
			int num;
			switch (_currChar)
			{
			case '0':
			case '1':
			case '2':
			case '3':
			case '4':
			case '5':
			case '6':
			case '7':
			case '8':
			case '9':
				num = _currChar - 48;
				break;
			case 'A':
			case 'B':
			case 'C':
			case 'D':
			case 'E':
			case 'F':
				num = _currChar - 55;
				break;
			case 'a':
			case 'b':
			case 'c':
			case 'd':
			case 'e':
			case 'f':
				num = _currChar - 87;
				break;
			default:
				num = LogError(_currChar);
				break;
			}
			int num2 = num;
			ScanNextChar(handleCRLF: true);
			if (_currChar == '>')
			{
				_token.Append((char)(num2 << 4));
				ScanNextChar(handleCRLF: true);
				break;
			}
			int num3 = num2 << 4;
			switch (_currChar)
			{
			case '0':
			case '1':
			case '2':
			case '3':
			case '4':
			case '5':
			case '6':
			case '7':
			case '8':
			case '9':
				num = _currChar - 48;
				break;
			case 'A':
			case 'B':
			case 'C':
			case 'D':
			case 'E':
			case 'F':
				num = _currChar - 55;
				break;
			case 'a':
			case 'b':
			case 'c':
			case 'd':
			case 'e':
			case 'f':
				num = _currChar - 87;
				break;
			default:
				num = LogError(_currChar);
				break;
			}
			num2 = num3 + num;
			_token.Append((char)num2);
			ScanNextChar(handleCRLF: true);
		}
		return Symbol = Symbol.HexString;
		static char LogError(char ch)
		{
			PdfSharpLogHost.Logger.LogError("Illegal character {char} in hex string.", ch);
			return '\0';
		}
	}

	public bool TryScanLiterally(string literal)
	{
		long position = Position;
		foreach (char c in literal)
		{
			if (_currChar != c)
			{
				Position = position;
				return false;
			}
			ScanNextChar(handleCRLF: false);
		}
		return true;
	}

	public long FindStreamStartPosition(PdfObjectID id)
	{
		long position = Position;
		if (_currChar == '\n')
		{
			Position++;
			return Position;
		}
		if (_currChar == '\r' && _nextChar == '\n')
		{
			Position += 2L;
			return Position;
		}
		int num = 0;
		while (_currChar == ' ')
		{
			num++;
			ScanNextChar(handleCRLF: true);
		}
		_ = 0;
		if (_logger.IsEnabled(LogLevel.Warning))
		{
			string message = FormattableString.Invariant($"Skipped {num} illegal blanks behind keyword 'stream' at position {position} in object {id}.");
			_logger.LogWarning(message);
		}
		if (_currChar == '\n')
		{
			Position++;
			return Position;
		}
		if (_currChar == '\r' && _nextChar == '\n')
		{
			Position += 2L;
			return Position;
		}
		if (_currChar == '\r')
		{
			if (_logger.IsEnabled(LogLevel.Warning))
			{
				string message = FormattableString.Invariant($"Keyword 'stream' followed by single CR is illegal at position {position} in object {id}.");
				_logger.LogWarning(message);
			}
			Position++;
			return Position;
		}
		if (_logger.IsEnabled(LogLevel.Warning))
		{
			string message = FormattableString.Invariant($"Keyword 'stream' followed by illegal bytes at position {position} in object {id}.");
			_logger.LogWarning(message);
		}
		return Position;
	}

	public byte[] ScanStream(long position, int length)
	{
		_pdfStream.Position = position;
		byte[] array = new byte[length];
		if (_pdfStream.Read(array, 0, length) != length)
		{
			throw new InvalidOperationException("Stream cannot be read. Please send us the PDF file so that we can fix this (issues (at) pdfsharp.net).");
		}
		Position = position + length;
		return array;
	}

	public int DetermineStreamLength(long start, int searchLength, SuppressExceptions? suppressObjectOrderExceptions = null)
	{
		int num = RandomReadRawString(start, searchLength).LastIndexOf("endstream", StringComparison.Ordinal);
		if (num == -1)
		{
			SuppressExceptions.HandleError(suppressObjectOrderExceptions, () =>
			{
				throw _003C060d67eb_002D6b7c_002D4452_002D9a56_002D937aa72bb541_003ETH.ObjectNotAvailableException_CannotRetrieveStreamLength();
			});
			return -1;
		}
		return num;
	}

	public bool TryScanEndStreamSymbol()
	{
		switch (_currChar)
		{
		case 'e':
			if (_nextChar == 'n')
			{
				return TryScanLiterally("endstream");
			}
			break;
		case '\r':
			if (_nextChar == 'e')
			{
				return TryScanLiterally("\rendstream");
			}
			if (_nextChar == '\n')
			{
				return TryScanLiterally("\r\nendstream");
			}
			break;
		case '\n':
			if (_nextChar == 'e')
			{
				return TryScanLiterally("\nendstream");
			}
			break;
		}
		return false;
	}

	public string ScanRawString(long position, int length)
	{
		_pdfStream.Position = position;
		byte[] array = new byte[length];
		_pdfStream.Read(array, 0, length);
		return PdfEncoders.RawEncoding.GetString(array, 0, array.Length);
	}

	internal char ScanNextChar(bool handleCRLF)
	{
		if (_idxChar >= _pdfLength)
		{
			_currChar = '\uffff';
			_nextChar = '\uffff';
		}
		else
		{
			_currChar = _nextChar;
			_nextChar = (char)_pdfStream.ReadByte();
			_idxChar++;
			if (handleCRLF && _currChar == '\r')
			{
				if (_nextChar == '\n')
				{
					_currChar = _nextChar;
					_nextChar = (char)_pdfStream.ReadByte();
					_idxChar++;
				}
				else
				{
					_currChar = '\n';
				}
			}
		}
		return _currChar;
	}

	private void ClearToken()
	{
		_token.Clear();
	}

	private char AppendAndScanNextChar()
	{
		if (_currChar == '\uffff')
		{
			ParserDiagnostics.ThrowParserException("Undetected EOF reached.");
		}
		_token.Append(_currChar);
		return ScanNextChar(handleCRLF: true);
	}

	public char MoveToNonWhiteSpace()
	{
		while (_currChar != '\uffff')
		{
			switch (_currChar)
			{
			case '\0':
			case '\t':
			case '\n':
			case '\f':
			case '\r':
			case ' ':
				break;
			default:
				return _currChar;
			}
			ScanNextChar(handleCRLF: true);
		}
		return _currChar;
	}

	public string DumpNeighborhoodOfPosition(long position = -1L, bool hex = false, int range = 25)
	{
		long position2 = _pdfStream.Position;
		if (position < 0)
		{
			position = Position;
		}
		long num = position - range;
		int num2 = range;
		int num3 = 2 * range;
		if (num < 0)
		{
			num2 += (int)num;
			num3 += (int)num;
			num = 0L;
		}
		long num4 = _pdfLength - (position + range);
		if (num4 < 0)
		{
			num3 += (int)num4;
		}
		_pdfStream.Position = num;
		byte[] array = new byte[num3];
		_pdfStream.Read(array, 0, num3);
		_pdfStream.Position = position2;
		StringBuilder stringBuilder = new StringBuilder(10 * num3);
		for (int i = 0; i < num3; i++)
		{
			if (hex)
			{
				if (i == num2)
				{
					stringBuilder.Append('‼');
				}
				int num5 = array[i];
				stringBuilder.Append(num5.ToString("X2"));
				stringBuilder.Append(' ');
				continue;
			}
			if (i == num2)
			{
				stringBuilder.Append('‼');
			}
			char c = (char)array[i];
			string text;
			if (c <= ' ')
			{
				switch (c)
				{
				case '\0':
					text = "◌";
					break;
				case '\r':
					text = "〈CR〉";
					break;
				case '\n':
					text = "〈LF〉";
					break;
				case '\t':
					text = "〈HT〉";
					break;
				case '\v':
					text = "〈VT〉";
					break;
				case ' ':
					text = "·";
					break;
				default:
				{
					int num5 = c;
					text = "⟬" + num5.ToString("X2") + "⟭";
					break;
				}
				}
			}
			else
			{
				text = c.ToString();
			}
			string value = text;
			stringBuilder.Append(value);
		}
		stringBuilder.Append($"\r\nPosition marked with ‼ is {position}");
		return stringBuilder.ToString();
	}

	internal static bool IsWhiteSpace(char ch)
	{
		return ch switch
		{
			'\0' => true, 
			'\t' => true, 
			'\n' => true, 
			'\f' => true, 
			'\r' => true, 
			' ' => true, 
			_ => false, 
		};
	}

	internal static bool IsDelimiter(char ch)
	{
		return ch switch
		{
			'(' => true, 
			')' => true, 
			'<' => true, 
			'>' => true, 
			'[' => true, 
			']' => true, 
			'{' => true, 
			'}' => true, 
			'/' => true, 
			'%' => true, 
			_ => false, 
		};
	}
}
