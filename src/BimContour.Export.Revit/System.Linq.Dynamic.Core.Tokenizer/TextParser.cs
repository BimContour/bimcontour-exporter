using System.Collections.Generic;
using System.Globalization;
using System.Linq.Dynamic.Core.Exceptions;

namespace System.Linq.Dynamic.Core.Tokenizer;

internal class TextParser
{
	private const char DefaultNumberDecimalSeparator = '.';

	private static readonly char[] EscapeCharacters = new char[8] { '\\', 'a', 'b', 'f', 'n', 'r', 't', 'v' };

	private readonly char _numberDecimalSeparator;

	private readonly string _text;

	private readonly int _textLen;

	private readonly ParsingConfig _parsingConfig;

	private readonly Dictionary<string, TokenId> _predefinedOperatorAliases;

	private int _textPos;

	private char _ch;

	public Token CurrentToken;

	public TextParser(ParsingConfig config, string text)
	{
		_parsingConfig = config;
		_predefinedOperatorAliases = new Dictionary<string, TokenId>(config.IsCaseSensitive ? StringComparer.Ordinal : StringComparer.OrdinalIgnoreCase)
		{
			{
				"eq",
				TokenId.Equal
			},
			{
				"equal",
				TokenId.Equal
			},
			{
				"ne",
				TokenId.ExclamationEqual
			},
			{
				"notequal",
				TokenId.ExclamationEqual
			},
			{
				"neq",
				TokenId.ExclamationEqual
			},
			{
				"lt",
				TokenId.LessThan
			},
			{
				"LessThan",
				TokenId.LessThan
			},
			{
				"le",
				TokenId.LessThanEqual
			},
			{
				"LessThanEqual",
				TokenId.LessThanEqual
			},
			{
				"gt",
				TokenId.GreaterThan
			},
			{
				"GreaterThan",
				TokenId.GreaterThan
			},
			{
				"ge",
				TokenId.GreaterThanEqual
			},
			{
				"GreaterThanEqual",
				TokenId.GreaterThanEqual
			},
			{
				"and",
				TokenId.DoubleAmpersand
			},
			{
				"AndAlso",
				TokenId.DoubleAmpersand
			},
			{
				"or",
				TokenId.DoubleBar
			},
			{
				"OrElse",
				TokenId.DoubleBar
			},
			{
				"not",
				TokenId.Exclamation
			},
			{
				"mod",
				TokenId.Percent
			}
		};
		_numberDecimalSeparator = config.NumberParseCulture?.NumberFormat.NumberDecimalSeparator[0] ?? '.';
		_text = text;
		_textLen = _text.Length;
		SetTextPos(0);
		NextToken();
	}

	public TextParser Clone()
	{
		TextParser textParser = new TextParser(_parsingConfig, _text);
		textParser.SetTextPos(_textPos);
		return textParser;
	}

	public char PeekNextChar()
	{
		if (_textPos + 1 >= _textLen)
		{
			return '\0';
		}
		return _text[_textPos + 1];
	}

	public void NextToken()
	{
		while (char.IsWhiteSpace(_ch))
		{
			NextChar();
		}
		int textPos = _textPos;
		TokenId tokenId;
		switch (_ch)
		{
		case '!':
			NextChar();
			if (_ch == '=')
			{
				NextChar();
				tokenId = TokenId.ExclamationEqual;
			}
			else
			{
				tokenId = TokenId.Exclamation;
			}
			break;
		case '%':
			NextChar();
			tokenId = TokenId.Percent;
			break;
		case '&':
			NextChar();
			if (_ch == '&')
			{
				NextChar();
				tokenId = TokenId.DoubleAmpersand;
			}
			else
			{
				tokenId = TokenId.Ampersand;
			}
			break;
		case '(':
			NextChar();
			tokenId = TokenId.OpenParen;
			break;
		case ')':
			NextChar();
			tokenId = TokenId.CloseParen;
			break;
		case '{':
			NextChar();
			tokenId = TokenId.OpenCurlyParen;
			break;
		case '}':
			NextChar();
			tokenId = TokenId.CloseCurlyParen;
			break;
		case '*':
			NextChar();
			tokenId = TokenId.Asterisk;
			break;
		case '+':
			NextChar();
			tokenId = TokenId.Plus;
			break;
		case ',':
			NextChar();
			tokenId = TokenId.Comma;
			break;
		case '-':
			NextChar();
			tokenId = TokenId.Minus;
			break;
		case '.':
			NextChar();
			tokenId = TokenId.Dot;
			break;
		case '/':
			NextChar();
			tokenId = TokenId.Slash;
			break;
		case ':':
			NextChar();
			tokenId = TokenId.Colon;
			break;
		case '<':
			NextChar();
			if (_ch == '=')
			{
				NextChar();
				tokenId = TokenId.LessThanEqual;
			}
			else if (_ch == '>')
			{
				NextChar();
				tokenId = TokenId.LessGreater;
			}
			else if (_ch == '<')
			{
				NextChar();
				tokenId = TokenId.DoubleLessThan;
			}
			else
			{
				tokenId = TokenId.LessThan;
			}
			break;
		case '=':
			NextChar();
			if (_ch == '=')
			{
				NextChar();
				tokenId = TokenId.DoubleEqual;
			}
			else if (_ch == '>')
			{
				NextChar();
				tokenId = TokenId.Lambda;
			}
			else
			{
				tokenId = TokenId.Equal;
			}
			break;
		case '>':
			NextChar();
			if (_ch == '=')
			{
				NextChar();
				tokenId = TokenId.GreaterThanEqual;
			}
			else if (_ch == '>')
			{
				NextChar();
				tokenId = TokenId.DoubleGreaterThan;
			}
			else
			{
				tokenId = TokenId.GreaterThan;
			}
			break;
		case '?':
			NextChar();
			if (_ch == '?')
			{
				NextChar();
				tokenId = TokenId.NullCoalescing;
			}
			else if (_ch == '.')
			{
				NextChar();
				tokenId = TokenId.NullPropagation;
			}
			else
			{
				tokenId = TokenId.Question;
			}
			break;
		case '[':
			NextChar();
			tokenId = TokenId.OpenBracket;
			break;
		case ']':
			NextChar();
			tokenId = TokenId.CloseBracket;
			break;
		case '|':
			NextChar();
			if (_ch == '|')
			{
				NextChar();
				tokenId = TokenId.DoubleBar;
			}
			else
			{
				tokenId = TokenId.Bar;
			}
			break;
		case '"':
		case '\'':
		{
			bool flag5 = false;
			char ch2 = _ch;
			NextChar();
			while (_textPos < _textLen && _ch != ch2)
			{
				char c = PeekNextChar();
				if (_ch == '\\')
				{
					if (EscapeCharacters.Contains(c))
					{
						NextChar();
					}
					if (c == '"')
					{
						NextChar();
					}
				}
				NextChar();
				if (_ch == ch2)
				{
					flag5 = !flag5;
				}
			}
			if (_textPos == _textLen && !flag5)
			{
				throw ParseError(_textPos, "Unterminated string literal");
			}
			NextChar();
			tokenId = TokenId.StringLiteral;
			break;
		}
		default:
		{
			bool flag = char.IsLetter(_ch);
			if (!flag)
			{
				bool flag2;
				switch (_ch)
				{
				case '$':
				case '@':
				case '^':
				case '_':
				case '~':
					flag2 = true;
					break;
				default:
					flag2 = false;
					break;
				}
				flag = flag2;
			}
			if (flag)
			{
				do
				{
					NextChar();
				}
				while (char.IsLetterOrDigit(_ch) || _ch == '_');
				tokenId = TokenId.Identifier;
			}
			else if (char.IsDigit(_ch))
			{
				tokenId = TokenId.IntegerLiteral;
				do
				{
					NextChar();
				}
				while (char.IsDigit(_ch));
				bool flag3 = false;
				char ch = _ch;
				if ((ch == 'B' || ch == 'b') ? true : false)
				{
					NextChar();
					ValidateBinaryChar();
					do
					{
						NextChar();
					}
					while (IsZeroOrOne(_ch));
					flag3 = true;
				}
				if (flag3)
				{
					break;
				}
				bool flag4 = false;
				ch = _ch;
				if ((ch == 'X' || ch == 'x') ? true : false)
				{
					NextChar();
					ValidateHexChar();
					do
					{
						NextChar();
					}
					while (IsHexChar(_ch));
					flag4 = true;
				}
				ch = _ch;
				if ((ch == 'L' || ch == 'U') ? true : false)
				{
					NextChar();
					if (_ch == 'L')
					{
						if (_text[_textPos - 1] != 'U')
						{
							throw ParseError(_textPos, "Invalid integer literal qualifier '{0}'", _text.Substring(_textPos - 1, 2));
						}
						NextChar();
					}
					ValidateExpression();
				}
				else
				{
					if (flag4)
					{
						break;
					}
					if (_ch == _numberDecimalSeparator)
					{
						tokenId = TokenId.RealLiteral;
						NextChar();
						ValidateDigit();
						do
						{
							NextChar();
						}
						while (char.IsDigit(_ch));
					}
					ch = _ch;
					if ((ch == 'E' || ch == 'e') ? true : false)
					{
						tokenId = TokenId.RealLiteral;
						NextChar();
						ch = _ch;
						if ((ch == '+' || ch == '-') ? true : false)
						{
							NextChar();
						}
						ValidateDigit();
						do
						{
							NextChar();
						}
						while (char.IsDigit(_ch));
					}
					ch = _ch;
					if ((ch == 'F' || ch == 'f') ? true : false)
					{
						NextChar();
					}
					ch = _ch;
					if ((ch == 'D' || ch == 'd') ? true : false)
					{
						NextChar();
					}
					ch = _ch;
					if ((ch == 'M' || ch == 'm') ? true : false)
					{
						NextChar();
					}
				}
			}
			else
			{
				if (_textPos != _textLen)
				{
					throw ParseError(_textPos, "Syntax error '{0}'", _ch);
				}
				tokenId = TokenId.End;
			}
			break;
		}
		}
		CurrentToken.Pos = textPos;
		CurrentToken.Text = _text.Substring(textPos, _textPos - textPos);
		CurrentToken.OriginalId = tokenId;
		CurrentToken.Id = GetAliasedTokenId(tokenId, CurrentToken.Text);
	}

	public void ValidateToken(TokenId tokenId, string? errorMessage = null)
	{
		if (CurrentToken.Id != tokenId)
		{
			throw ParseError(errorMessage ?? "Syntax error");
		}
	}

	public bool TokenIsIdentifier(string id)
	{
		if (CurrentToken.Id == TokenId.Identifier)
		{
			return string.Equals(id, CurrentToken.Text, StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	public bool TryGetToken(string[] ids, TokenId[] tokenIds, out Token token)
	{
		token = default;
		if (ids.Any(TokenIsIdentifier))
		{
			token = CurrentToken;
			return true;
		}
		if (tokenIds.Any((TokenId tokenId) => tokenId == CurrentToken.Id))
		{
			token = CurrentToken;
			return true;
		}
		return false;
	}

	private void SetTextPos(int pos)
	{
		_textPos = pos;
		_ch = ((_textPos < _textLen) ? _text[_textPos] : '\0');
	}

	private void NextChar()
	{
		if (_textPos < _textLen)
		{
			_textPos++;
		}
		_ch = ((_textPos < _textLen) ? _text[_textPos] : '\0');
	}

	private void ValidateExpression()
	{
		if (char.IsLetterOrDigit(_ch))
		{
			throw ParseError(_textPos, "Expression expected");
		}
	}

	private void ValidateDigit()
	{
		if (!char.IsDigit(_ch))
		{
			throw ParseError(_textPos, "Digit expected");
		}
	}

	private void ValidateHexChar()
	{
		if (!IsHexChar(_ch))
		{
			throw ParseError(_textPos, "Hexadecimal character expected");
		}
	}

	private void ValidateBinaryChar()
	{
		if (!IsZeroOrOne(_ch))
		{
			throw ParseError(_textPos, "Binary character expected");
		}
	}

	private Exception ParseError(string format, params object[] args)
	{
		return ParseError(CurrentToken.Pos, format, args);
	}

	private TokenId GetAliasedTokenId(TokenId tokenId, string alias)
	{
		if (tokenId != TokenId.Identifier || !_predefinedOperatorAliases.TryGetValue(alias, out var value))
		{
			return tokenId;
		}
		return value;
	}

	private static Exception ParseError(int pos, string format, params object[] args)
	{
		return new ParseException(string.Format(CultureInfo.CurrentCulture, format, args), pos);
	}

	private static bool IsHexChar(char c)
	{
		if (char.IsDigit(c))
		{
			return true;
		}
		if (c <= '\u007f')
		{
			c = (char)(c | 0x20);
			if (c >= 'a')
			{
				return c <= 'f';
			}
			return false;
		}
		return false;
	}

	private static bool IsZeroOrOne(char c)
	{
		if (c == '0' || c == '1')
		{
			return true;
		}
		return false;
	}
}
