using System.Text;

namespace PdfSharp.Pdf.Internal;

internal sealed class AnsiEncoding : Encoding
{
	private static readonly char[] AnsiToUnicode = new char[256]
	{
		'\0', '\u0001', '\u0002', '\u0003', '\u0004', '\u0005', '\u0006', '\a', '\b', '\t',
		'\n', '\v', '\f', '\r', '\u000e', '\u000f', '\u0010', '\u0011', '\u0012', '\u0013',
		'\u0014', '\u0015', '\u0016', '\u0017', '\u0018', '\u0019', '\u001a', '\u001b', '\u001c', '\u001d',
		'\u001e', '\u001f', ' ', '!', '"', '#', '$', '%', '&', '\'',
		'(', ')', '*', '+', ',', '-', '.', '/', '0', '1',
		'2', '3', '4', '5', '6', '7', '8', '9', ':', ';',
		'<', '=', '>', '?', '@', 'A', 'B', 'C', 'D', 'E',
		'F', 'G', 'H', 'I', 'J', 'K', 'L', 'M', 'N', 'O',
		'P', 'Q', 'R', 'S', 'T', 'U', 'V', 'W', 'X', 'Y',
		'Z', '[', '\\', ']', '^', '_', '`', 'a', 'b', 'c',
		'd', 'e', 'f', 'g', 'h', 'i', 'j', 'k', 'l', 'm',
		'n', 'o', 'p', 'q', 'r', 's', 't', 'u', 'v', 'w',
		'x', 'y', 'z', '{', '|', '}', '~', '\u007f', '€', '\u0081',
		'‚', 'ƒ', '„', '…', '†', '‡', 'ˆ', '‰', 'Š', '‹',
		'Œ', '\u008d', 'Ž', '\u008f', '\u0090', '‘', '’', '“', '”', '•',
		'–', '—', '\u02dc', '™', 'š', '›', 'œ', '\u009d', 'ž', 'Ÿ',
		'\u00a0', '¡', '¢', '£', '¤', '¥', '¦', '§', '\u00a8', '©',
		'ª', '«', '¬', '\u00ad', '®', '\u00af', '°', '±', '²', '³',
		'\u00b4', 'µ', '¶', '·', '\u00b8', '¹', 'º', '»', '¼', '½',
		'¾', '¿', 'À', 'Á', 'Â', 'Ã', 'Ä', 'Å', 'Æ', 'Ç',
		'È', 'É', 'Ê', 'Ë', 'Ì', 'Í', 'Î', 'Ï', 'Ð', 'Ñ',
		'Ò', 'Ó', 'Ô', 'Õ', 'Ö', '×', 'Ø', 'Ù', 'Ú', 'Û',
		'Ü', 'Ý', 'Þ', 'ß', 'à', 'á', 'â', 'ã', 'ä', 'å',
		'æ', 'ç', 'è', 'é', 'ê', 'ë', 'ì', 'í', 'î', 'ï',
		'ð', 'ñ', 'ò', 'ó', 'ô', 'õ', 'ö', '÷', 'ø', 'ù',
		'ú', 'û', 'ü', 'ý', 'þ', 'ÿ'
	};

	public override int GetByteCount(char[] chars, int index, int count)
	{
		return count;
	}

	public override int GetBytes(char[] chars, int charIndex, int charCount, byte[] bytes, int byteIndex)
	{
		int result = charCount;
		while (charCount > 0)
		{
			char ch = chars[charIndex];
			bytes[byteIndex] = (byte)UnicodeToAnsi(ch);
			byteIndex++;
			charIndex++;
			charCount--;
		}
		return result;
	}

	public override int GetCharCount(byte[] bytes, int index, int count)
	{
		return count;
	}

	public override int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex)
	{
		for (int num = byteCount; num > 0; num--)
		{
			chars[charIndex] = AnsiToUnicode[bytes[byteIndex]];
			byteIndex++;
			charIndex++;
		}
		return byteCount;
	}

	public override int GetMaxByteCount(int charCount)
	{
		return charCount;
	}

	public override int GetMaxCharCount(int byteCount)
	{
		return byteCount;
	}

	public static bool IsAnsi(char ch)
	{
		if (ch >= '\u00a0')
		{
			if (ch <= 'ÿ')
			{
				goto IL_001a;
			}
		}
		else if (ch < '\u0080')
		{
			goto IL_001a;
		}
		bool flag = false;
		goto IL_0020;
		IL_0020:
		if (flag)
		{
			return true;
		}
		return ch switch
		{
			'€' => true, 
			'\u0081' => false, 
			'‚' => true, 
			'ƒ' => true, 
			'„' => true, 
			'…' => true, 
			'†' => true, 
			'‡' => true, 
			'ˆ' => true, 
			'‰' => true, 
			'Š' => true, 
			'‹' => true, 
			'Œ' => true, 
			'\u008d' => false, 
			'Ž' => true, 
			'\u008f' => false, 
			'\u0090' => false, 
			'‘' => true, 
			'’' => true, 
			'“' => true, 
			'”' => true, 
			'•' => true, 
			'–' => true, 
			'—' => true, 
			'\u02dc' => true, 
			'™' => true, 
			'š' => true, 
			'›' => true, 
			'œ' => true, 
			'\u009d' => false, 
			'ž' => true, 
			'Ÿ' => true, 
			_ => false, 
		};
		IL_001a:
		flag = true;
		goto IL_0020;
	}

	public static bool IsAnsi(string s)
	{
		int length = s.Length;
		int num = 0;
		while (num < length)
		{
			char c = s[num];
			if (c >= '\u00a0')
			{
				if (c <= 'ÿ')
				{
					goto IL_0030;
				}
			}
			else if (c < '\u0080')
			{
				goto IL_0030;
			}
			bool flag = false;
			goto IL_0036;
			IL_0036:
			if (!flag && !(c switch
			{
				'€' => true, 
				'\u0081' => false, 
				'‚' => true, 
				'ƒ' => true, 
				'„' => true, 
				'…' => true, 
				'†' => true, 
				'‡' => true, 
				'ˆ' => true, 
				'‰' => true, 
				'Š' => true, 
				'‹' => true, 
				'Œ' => true, 
				'\u008d' => false, 
				'Ž' => true, 
				'\u008f' => false, 
				'\u0090' => false, 
				'‘' => true, 
				'’' => true, 
				'“' => true, 
				'”' => true, 
				'•' => true, 
				'–' => true, 
				'—' => true, 
				'\u02dc' => true, 
				'™' => true, 
				'š' => true, 
				'›' => true, 
				'œ' => true, 
				'\u009d' => false, 
				'ž' => true, 
				'Ÿ' => true, 
				_ => false, 
			}))
			{
				return false;
			}
			num++;
			continue;
			IL_0030:
			flag = true;
			goto IL_0036;
		}
		return true;
	}

	public static bool IsAnsi(int[] codePoints)
	{
		int num = codePoints.Length;
		int num2 = 0;
		while (num2 < num)
		{
			int num3 = codePoints[num2];
			if (num3 >= 160)
			{
				if (num3 <= 255)
				{
					goto IL_0029;
				}
			}
			else if (num3 < 128)
			{
				goto IL_0029;
			}
			bool flag = false;
			goto IL_002f;
			IL_002f:
			if (!flag && !(num3 switch
			{
				8364 => true, 
				129 => false, 
				8218 => true, 
				402 => true, 
				8222 => true, 
				8230 => true, 
				8224 => true, 
				8225 => true, 
				710 => true, 
				8240 => true, 
				352 => true, 
				8249 => true, 
				338 => true, 
				141 => false, 
				381 => true, 
				143 => false, 
				144 => false, 
				8216 => true, 
				8217 => true, 
				8220 => true, 
				8221 => true, 
				8226 => true, 
				8211 => true, 
				8212 => true, 
				732 => true, 
				8482 => true, 
				353 => true, 
				8250 => true, 
				339 => true, 
				157 => false, 
				382 => true, 
				376 => true, 
				_ => false, 
			}))
			{
				return false;
			}
			num2++;
			continue;
			IL_0029:
			flag = true;
			goto IL_002f;
		}
		return true;
	}

	public static char UnicodeToAnsi(char ch, char nonAnsi = '?')
	{
		if (ch >= '\u00a0')
		{
			if (ch <= 'ÿ')
			{
				goto IL_001a;
			}
		}
		else if (ch < '\u0080')
		{
			goto IL_001a;
		}
		bool flag = false;
		goto IL_0020;
		IL_0020:
		if (flag)
		{
			return ch;
		}
		return ch switch
		{
			'€' => '\u0080', 
			'\u0081' => '\u0081', 
			'‚' => '\u0082', 
			'ƒ' => '\u0083', 
			'„' => '\u0084', 
			'…' => '\u0085', 
			'†' => '\u0086', 
			'‡' => '\u0087', 
			'ˆ' => '\u0088', 
			'‰' => '\u0089', 
			'Š' => '\u008a', 
			'‹' => '\u008b', 
			'Œ' => '\u008c', 
			'\u008d' => '\u008d', 
			'Ž' => '\u008e', 
			'\u008f' => '\u008f', 
			'\u0090' => '\u0090', 
			'‘' => '\u0091', 
			'’' => '\u0092', 
			'“' => '\u0093', 
			'”' => '\u0094', 
			'•' => '\u0095', 
			'–' => '\u0096', 
			'—' => '\u0097', 
			'\u02dc' => '\u0098', 
			'™' => '\u0099', 
			'š' => '\u009a', 
			'›' => '\u009b', 
			'œ' => '\u009c', 
			'\u009d' => '\u009d', 
			'ž' => '\u009e', 
			'Ÿ' => '\u009f', 
			_ => nonAnsi, 
		};
		IL_001a:
		flag = true;
		goto IL_0020;
	}
}
