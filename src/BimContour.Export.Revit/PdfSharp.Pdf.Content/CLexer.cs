using System;
using System.Globalization;
using System.IO;
using System.Text;
using Microsoft.Extensions.Logging;
using PdfSharp.Internal;
using PdfSharp.Logging;

namespace PdfSharp.Pdf.Content;

internal class CLexer
{
	private static readonly double[] PowersOf10 = new double[11]
	{
		1.0, 10.0, 100.0, 1000.0, 10000.0, 100000.0, 1000000.0, 10000000.0, 100000000.0, 1000000000.0,
		10000000000.0
	};

	private readonly byte[] _content;

	private int _charIndex;

	private char _currChar;

	private char _nextChar;

	private readonly StringBuilder _token = new StringBuilder();

	private long _tokenAsLong;

	private double _tokenAsReal;

	public CSymbol Symbol { get; set; }

	public string Token => _token.ToString();

	internal int TokenToInteger => (int)_tokenAsLong;

	internal double TokenToReal => _tokenAsReal;

	public int ContLength => _content.Length;

	public int Position
	{
		get
		{
			return _charIndex;
		}
		set
		{
			_charIndex = value;
			_currChar = (char)_content[_charIndex - 1];
			_nextChar = (char)_content[_charIndex - 1];
		}
	}

	public CLexer(byte[] content)
	{
		_content = content;
		_charIndex = 0;
	}

	public CLexer(MemoryStream content)
	{
		_content = content.ToArray();
		_charIndex = 0;
	}

	public CSymbol ScanNextToken()
	{
		while (true)
		{
			ClearToken();
			char c = MoveToNonWhiteSpace();
			switch (c)
			{
			case '%':
				break;
			case '/':
				return Symbol = ScanName();
			case '+':
			case '-':
				return Symbol = ScanNumber();
			case '[':
				ScanNextChar();
				return Symbol = CSymbol.BeginArray;
			case ']':
				ScanNextChar();
				return Symbol = CSymbol.EndArray;
			case '(':
				return Symbol = ScanLiteralString();
			case '<':
				if (_nextChar == '<')
				{
					return Symbol = ScanDictionary();
				}
				return Symbol = ScanHexadecimalString();
			case '.':
				return Symbol = ScanNumber();
			case '"':
			case '\'':
				return Symbol = ScanOperator();
			default:
				if (char.IsDigit(c))
				{
					return Symbol = ScanNumber();
				}
				if (char.IsLetter(c))
				{
					return Symbol = ScanOperator();
				}
				if (c == '\uffff')
				{
					return Symbol = CSymbol.Eof;
				}
				ContentReaderDiagnostics.HandleUnexpectedCharacter(c);
				return Symbol = CSymbol.None;
			}
			ScanComment();
		}
	}

	public CSymbol ScanComment()
	{
		ClearToken();
		char c;
		while ((c = AppendAndScanNextChar()) != '\n' && c != '\uffff')
		{
		}
		return Symbol = CSymbol.Comment;
	}

	public CSymbol ScanInlineImage()
	{
		bool flag = false;
		do
		{
			ScanNextToken();
			bool flag2 = !flag && Symbol == CSymbol.Name;
			if (flag2)
			{
				string token = Token;
				bool flag3 = ((token == "/ASCII85Decode" || token == "/A85") ? true : false);
				flag2 = flag3;
			}
			if (flag2)
			{
				flag = true;
			}
		}
		while (Symbol != CSymbol.Operator || Token != "ID");
		if (flag)
		{
			while (_currChar != '\uffff' && (_currChar != '~' || _nextChar != '>'))
			{
				ScanNextChar();
			}
			if (_currChar == '\uffff')
			{
				ContentReaderDiagnostics.HandleUnexpectedCharacter(_currChar);
			}
		}
		while (_currChar != '\uffff')
		{
			if (IsWhiteSpace(_currChar))
			{
				if (ScanNextChar() == 'E' && ScanNextChar() == 'I' && IsWhiteSpace(ScanNextChar()))
				{
					break;
				}
			}
			else
			{
				ScanNextChar();
			}
		}
		if (_currChar == '\uffff')
		{
			ContentReaderDiagnostics.HandleUnexpectedCharacter(_currChar);
		}
		return CSymbol.None;
	}

	public CSymbol ScanName()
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
				ScanNextChar();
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
				ScanNextChar();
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
		return Symbol = CSymbol.Name;
		static char LogError(char ch)
		{
			PdfSharpLogHost.Logger.LogError("Illegal character {char} in hex string.", ch);
			return '\0';
		}
	}

	protected CSymbol ScanDictionary()
	{
		ClearToken();
		_token.Append(_currChar);
		_token.Append(ScanNextChar());
		bool flag = false;
		bool flag2 = false;
		int num = 0;
		int num2 = 0;
		while (true)
		{
			char c;
			_token.Append(c = ScanNextChar());
			if (c == '<')
			{
				if (_nextChar == '<')
				{
					_token.Append(ScanNextChar());
					num++;
				}
				else
				{
					flag2 = true;
				}
				continue;
			}
			if (!flag2 && c == '(')
			{
				if (flag)
				{
					num2++;
					continue;
				}
				flag = true;
				num2 = 0;
				continue;
			}
			if (flag && c == ')')
			{
				if (num2 > 0)
				{
					num2--;
				}
				else
				{
					flag = false;
				}
				continue;
			}
			if (flag && c == '\\')
			{
				_token.Append(ScanNextChar());
				continue;
			}
			switch (c)
			{
			case '>':
				if (flag2)
				{
					flag2 = false;
				}
				else if (_nextChar == '>')
				{
					_token.Append(ScanNextChar());
					if (num <= 0)
					{
						ScanNextChar();
						return CSymbol.Dictionary;
					}
					num--;
				}
				break;
			case '\uffff':
				ContentReaderDiagnostics.HandleUnexpectedCharacter(c);
				break;
			}
		}
	}

	public CSymbol ScanNumber()
	{
		long num = 0L;
		int num2 = 0;
		int num3 = 0;
		bool flag = false;
		bool flag2 = false;
		ClearToken();
		char c = _currChar;
		if ((c == '+' || c == '-') ? true : false)
		{
			if (c == '-')
			{
				flag2 = true;
			}
			_token.Append(c);
			c = ScanNextChar();
		}
		while (true)
		{
			if (char.IsDigit(c))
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
			c = ScanNextChar();
		}
		if (num2 > 18 || num3 > 10)
		{
			_tokenAsReal = double.Parse(_token.ToString(), CultureInfo.InvariantCulture);
			return CSymbol.Real;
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
			return CSymbol.Real;
		}
		_tokenAsLong = num;
		_tokenAsReal = Convert.ToDouble(num);
		if (num >= int.MinValue && num < int.MaxValue)
		{
			return CSymbol.Integer;
		}
		return CSymbol.Real;
	}

	public CSymbol ScanOperator()
	{
		ClearToken();
		char ch = _currChar;
		while (IsOperatorChar(ch))
		{
			ch = AppendAndScanNextChar();
		}
		return Symbol = CSymbol.Operator;
	}

	public CSymbol ScanLiteralString()
	{
		ClearToken();
		int num = 0;
		char c = ScanNextChar();
		if (c == 'þ' && _nextChar == 'ÿ')
		{
			ScanNextChar();
			char c2 = ScanNextChar();
			if (c2 == ')')
			{
				ScanNextChar();
				return Symbol = CSymbol.String;
			}
			char c3 = ScanNextChar();
			c = (char)(((uint)c2 << 8) + c3);
			while (true)
			{
				switch (c)
				{
				case '(':
					num++;
					break;
				case ')':
					if (num == 0)
					{
						ScanNextChar();
						return Symbol = CSymbol.String;
					}
					num--;
					break;
				case '\\':
					c = ScanNextChar();
					switch (c)
					{
					case 'n':
						c = '\n';
						break;
					case 'r':
						c = '\r';
						break;
					case 't':
						c = '\t';
						break;
					case 'b':
						c = '\b';
						break;
					case 'f':
						c = '\f';
						break;
					case '(':
						c = '(';
						break;
					case ')':
						c = ')';
						break;
					case '\\':
						c = '\\';
						break;
					case '\n':
						c = ScanNextChar();
						continue;
					default:
					{
						if (!char.IsDigit(c))
						{
							break;
						}
						int num2 = c - 48;
						if (char.IsDigit(_nextChar))
						{
							num2 = num2 * 8 + ScanNextChar() - 48;
							if (char.IsDigit(_nextChar))
							{
								num2 = num2 * 8 + ScanNextChar() - 48;
							}
						}
						c = (char)num2;
						break;
					}
					}
					break;
				}
				_token.Append(c);
				c2 = ScanNextChar();
				if (c2 == ')')
				{
					break;
				}
				c3 = ScanNextChar();
				c = (char)(((uint)c2 << 8) + c3);
			}
			ScanNextChar();
			return Symbol = CSymbol.String;
		}
		if (c == 'ÿ' && _nextChar == 'þ')
		{
			return Symbol = CSymbol.None;
		}
		while (true)
		{
			switch (c)
			{
			case '(':
				num++;
				break;
			case ')':
				if (num == 0)
				{
					ScanNextChar();
					return Symbol = CSymbol.String;
				}
				num--;
				break;
			case '\\':
				c = ScanNextChar();
				switch (c)
				{
				case 'n':
					c = '\n';
					break;
				case 'r':
					c = '\r';
					break;
				case 't':
					c = '\t';
					break;
				case 'b':
					c = '\b';
					break;
				case 'f':
					c = '\f';
					break;
				case '(':
					c = '(';
					break;
				case ')':
					c = ')';
					break;
				case '\\':
					c = '\\';
					break;
				case '\n':
					c = ScanNextChar();
					continue;
				default:
				{
					if (!char.IsDigit(c))
					{
						break;
					}
					int num3 = c - 48;
					if (char.IsDigit(_nextChar))
					{
						num3 = num3 * 8 + ScanNextChar() - 48;
						if (char.IsDigit(_nextChar))
						{
							num3 = num3 * 8 + ScanNextChar() - 48;
						}
					}
					c = (char)num3;
					break;
				}
				}
				break;
			}
			_token.Append(c);
			c = ScanNextChar();
		}
	}

	public CSymbol ScanHexadecimalString()
	{
		ClearToken();
		ScanNextChar();
		while (true)
		{
			MoveToNonWhiteSpace();
			if (_currChar == '>')
			{
				ScanNextChar();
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
			ScanNextChar();
			if (_currChar == '>')
			{
				_token.Append((char)(num2 << 4));
				ScanNextChar();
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
			ScanNextChar();
		}
		string text = _token.ToString();
		int length = text.Length;
		if (length > 2 && text[0] == 'þ' && text[1] == 'ÿ')
		{
			_token.Length = 0;
			for (int i = 2; i < length; i += 2)
			{
				_token.Append((char)(((uint)text[i] << 8) + text[i + 1]));
			}
		}
		return Symbol = CSymbol.HexString;
		static char LogError(char ch)
		{
			PdfSharpLogHost.Logger.LogError("Illegal character '{char}' in hex string.", ch);
			return '\0';
		}
	}

	private char ScanNextChar()
	{
		if (ContLength <= _charIndex)
		{
			_currChar = _nextChar;
			_nextChar = '\uffff';
		}
		else
		{
			_currChar = _nextChar;
			_nextChar = (char)_content[_charIndex++];
			if (_currChar == '\r')
			{
				if (_nextChar == '\n')
				{
					_currChar = _nextChar;
					if (ContLength <= _charIndex)
					{
						_nextChar = '\uffff';
					}
					else
					{
						_nextChar = (char)_content[_charIndex++];
					}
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
		_token.Length = 0;
		_tokenAsLong = 0L;
		_tokenAsReal = 0.0;
	}

	internal char AppendAndScanNextChar()
	{
		_token.Append(_currChar);
		return ScanNextChar();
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
			ScanNextChar();
		}
		return _currChar;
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

	internal static bool IsOperatorChar(char ch)
	{
		if (char.IsLetter(ch))
		{
			return true;
		}
		return ch switch
		{
			'*' => true, 
			'\'' => true, 
			'"' => true, 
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
			'/' => true, 
			'%' => true, 
			_ => false, 
		};
	}
}
