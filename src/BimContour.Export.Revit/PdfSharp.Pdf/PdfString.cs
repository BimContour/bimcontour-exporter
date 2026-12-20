using System;
using System.Diagnostics;
using System.Text;
using PdfSharp.Internal;
using PdfSharp.Pdf.IO;
using PdfSharp.Pdf.Internal;

namespace PdfSharp.Pdf;

[DebuggerDisplay("({Value})")]
internal sealed class PdfString : PdfItem
{
	private PdfStringFlags _flags;

	private string? _value;

	private static readonly char[] Encode = new char[256]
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
		'x', 'y', 'z', '{', '|', '}', '~', '\u007f', '•', '†',
		'‡', '…', '—', '–', 'ƒ', '⁄', '‹', '›', '−', '‰',
		'„', '“', '”', '‘', '’', '‚', '™', 'ﬁ', 'ﬂ', 'Ł',
		'Œ', 'Š', 'Ÿ', 'Ž', 'ı', 'ł', 'œ', 'š', 'ž', '\ufffd',
		'€', '¡', '¢', '£', '¤', '¥', '¦', '§', '\u00a8', '©',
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

	public int Length => _value?.Length ?? 0;

	public PdfStringEncoding Encoding => (PdfStringEncoding)(_flags & PdfStringFlags.EncodingMask);

	public bool HexLiteral => (_flags & PdfStringFlags.HexLiteral) != 0;

	internal PdfStringFlags Flags => _flags;

	public string Value => _value ?? "";

	public PdfString()
	{
	}

	public PdfString(string value)
	{
		if (!IsRawEncoding(value))
		{
			_flags = PdfStringFlags.Unicode;
		}
		_value = value;
	}

	public PdfString(string value, PdfStringEncoding encoding)
	{
		switch (encoding)
		{
		default:
			throw new ArgumentOutOfRangeException("encoding");
		case PdfStringEncoding.RawEncoding:
		case PdfStringEncoding.StandardEncoding:
		case PdfStringEncoding.PDFDocEncoding:
		case PdfStringEncoding.WinAnsiEncoding:
		case PdfStringEncoding.MacRomanEncoding:
		case PdfStringEncoding.Unicode:
			_value = value;
			_flags = (PdfStringFlags)encoding;
			break;
		}
	}

	internal PdfString(string? value, PdfStringFlags flags)
	{
		_value = value ?? "";
		_flags = flags;
	}

	internal static byte[] ToRawBytes(string? value)
	{
		if (value != null)
		{
			return PdfEncoders.RawEncoding.GetBytes(value);
		}
		return Array.Empty<byte>();
	}

	internal static string FromRawBytes(byte[] value)
	{
		return PdfEncoders.RawEncoding.GetString(value, 0, value.Length);
	}

	internal static string FromRawBytes(byte[] value, ref PdfStringFlags flagsToUpdate, PdfStringEncoding? encoding = null)
	{
		if (encoding.HasValue)
		{
			ChangeEncoding(ref flagsToUpdate, encoding.Value);
		}
		return FromRawBytes(value);
	}

	private static void ChangeEncoding(ref PdfStringFlags flagsToUpdate, PdfStringEncoding encoding)
	{
		if (flagsToUpdate != (PdfStringFlags)encoding)
		{
			flagsToUpdate = (PdfStringFlags)(flagsToUpdate - (flagsToUpdate & PdfStringFlags.EncodingMask) + encoding);
		}
	}

	internal byte[] GetRawBytes()
	{
		return ToRawBytes(_value);
	}

	internal void SetRawBytes(byte[] value, PdfStringEncoding? encoding = null)
	{
		_value = FromRawBytes(value, ref _flags, encoding);
	}

	internal bool TryRereadAsUnicode()
	{
		return TryRereadAsUnicode(ref _value, ref _flags);
	}

	internal static bool TryRereadAsUnicode(ref string? value, ref PdfStringFlags flagsToUpdate)
	{
		bool flag = TryRereadAsUnicode(ref value);
		if (flag)
		{
			ChangeEncoding(ref flagsToUpdate, PdfStringEncoding.Unicode);
		}
		return flag;
	}

	private static bool TryRereadAsUnicode(ref string? value)
	{
		string text = value;
		if (text != null && text.Length >= 2 && text[0] == 'þ' && text[1] == 'ÿ')
		{
			StringBuilder stringBuilder = new StringBuilder(value);
			int num = stringBuilder.Length;
			if ((num & 1) == 1)
			{
				stringBuilder.Append(0);
				num++;
				DebugBreak.Break();
			}
			StringBuilder stringBuilder2 = new StringBuilder();
			for (int i = 2; i < num; i += 2)
			{
				stringBuilder2.Append((char)(256 * stringBuilder[i] + stringBuilder[i + 1]));
			}
			value = stringBuilder2.ToString();
			return true;
		}
		text = value;
		if (text != null && text.Length >= 3 && text[0] == 'ï' && text[1] == '»' && text[2] == '¿')
		{
			text = value;
			byte[] bytes = ToRawBytes(text.Substring(3, text.Length - 3));
			value = System.Text.Encoding.UTF8.GetString(bytes);
			return true;
		}
		return false;
	}

	public override string ToString()
	{
		PdfStringEncoding encoding = (PdfStringEncoding)(_flags & PdfStringFlags.EncodingMask);
		if ((_flags & PdfStringFlags.HexLiteral) != 0)
		{
			return PdfEncoders.ToHexStringLiteral(Value, encoding, null);
		}
		return PdfEncoders.ToStringLiteral(Value, encoding, null);
	}

	public string ToStringFromPdfDocEncoded()
	{
		if (_value == null)
		{
			return "";
		}
		int length = _value.Length;
		char[] array = new char[length];
		for (int i = 0; i < length; i++)
		{
			char c = _value[i];
			if (c <= 'ÿ')
			{
				array[i] = Encode[(uint)c];
				continue;
			}
			throw new InvalidOperationException("DocEncoded string contains char greater 255.");
		}
		StringBuilder stringBuilder = new StringBuilder(length);
		for (int j = 0; j < length; j++)
		{
			stringBuilder.Append(array[j]);
		}
		return stringBuilder.ToString();
	}

	[Conditional("DEBUG")]
	private static void AssertRawEncoding(string s)
	{
		if (!string.IsNullOrEmpty(s))
		{
			int length = s.Length;
			for (int i = 0; i < length; i++)
			{
			}
		}
	}

	private static bool IsRawEncoding(string s)
	{
		if (string.IsNullOrEmpty(s))
		{
			return true;
		}
		int length = s.Length;
		for (int i = 0; i < length; i++)
		{
			if (s[i] >= 'Ā')
			{
				return false;
			}
		}
		return true;
	}

	internal override void WriteObject(PdfWriter writer)
	{
		writer.Write(this);
	}
}
