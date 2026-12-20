using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using PdfSharp.Pdf.Advanced;
using PdfSharp.Pdf.Internal;
using PdfSharp.Pdf.Security;

namespace PdfSharp.Pdf.IO;

internal class PdfWriter
{
	private enum CharCat
	{
		NewLine,
		Character,
		Delimiter
	}

	private class StackItem
	{
		public readonly PdfObject Object;

		public bool HasStream;

		public StackItem(PdfObject value)
		{
			Object = value;
		}
	}

	private PdfWriterLayout _layout;

	private PdfWriterOptions _options;

	private int _indent = 2;

	private int _writeIndent;

	private CharCat _lastCat;

	private Stream _stream;

	private readonly List<StackItem> _stack = new List<StackItem>();

	private int _commentPosition;

	public long Position => _stream.Position;

	public PdfWriterLayout Layout
	{
		get
		{
			return _layout;
		}
		set
		{
			_layout = value;
		}
	}

	public PdfWriterOptions Options
	{
		get
		{
			return _options;
		}
		set
		{
			_options = value;
		}
	}

	internal int Indent
	{
		get
		{
			return _indent;
		}
		set
		{
			_indent = value;
		}
	}

	private string IndentBlanks => new string(' ', _writeIndent);

	internal Stream Stream => _stream;

	internal PdfStandardSecurityHandler? EffectiveSecurityHandler { get; set; }

	public PdfWriter(Stream pdfStream, PdfStandardSecurityHandler? effectiveSecurityHandler)
	{
		_stream = pdfStream;
		EffectiveSecurityHandler = effectiveSecurityHandler;
	}

	public void Close(bool closeUnderlyingStream)
	{
		if ((_stream != null) & closeUnderlyingStream)
		{
			_stream.Close();
		}
		_stream = null;
	}

	public void Close()
	{
		Close(closeUnderlyingStream: true);
	}

	public void Write(bool value)
	{
		WriteSeparator(CharCat.Character);
		WriteRaw(value ? "true" : "false");
		_lastCat = CharCat.Character;
	}

	public void Write(PdfBoolean value)
	{
		WriteSeparator(CharCat.Character);
		WriteRaw(value.Value ? "true" : "false");
		_lastCat = CharCat.Character;
	}

	public void Write(int value)
	{
		WriteSeparator(CharCat.Character);
		WriteRaw(value.ToString(CultureInfo.InvariantCulture));
		_lastCat = CharCat.Character;
	}

	public void Write(long value)
	{
		WriteSeparator(CharCat.Character);
		WriteRaw(value.ToString(CultureInfo.InvariantCulture));
		_lastCat = CharCat.Character;
	}

	public void Write(uint value)
	{
		WriteSeparator(CharCat.Character);
		WriteRaw(value.ToString(CultureInfo.InvariantCulture));
		_lastCat = CharCat.Character;
	}

	public void Write(PdfInteger value)
	{
		WriteSeparator(CharCat.Character);
		_lastCat = CharCat.Character;
		WriteRaw(value.Value.ToString(CultureInfo.InvariantCulture));
	}

	public void Write(PdfUInteger value)
	{
		WriteSeparator(CharCat.Character);
		_lastCat = CharCat.Character;
		WriteRaw(value.Value.ToString(CultureInfo.InvariantCulture));
	}

	public void Write(PdfLongInteger value)
	{
		WriteSeparator(CharCat.Character);
		_lastCat = CharCat.Character;
		WriteRaw(value.Value.ToString(CultureInfo.InvariantCulture));
	}

	public void Write(double value)
	{
		WriteSeparator(CharCat.Character);
		WriteRaw(value.ToString("0.#######", CultureInfo.InvariantCulture));
		_lastCat = CharCat.Character;
	}

	public void Write(PdfReal value)
	{
		WriteSeparator(CharCat.Character);
		WriteRaw(value.Value.ToString("0.#######", CultureInfo.InvariantCulture));
		_lastCat = CharCat.Character;
	}

	public void Write(PdfString value)
	{
		WriteSeparator(CharCat.Delimiter);
		PdfStringEncoding encoding = (PdfStringEncoding)(value.Flags & PdfStringFlags.EncodingMask);
		string rawString = (((value.Flags & PdfStringFlags.HexLiteral) == 0) ? PdfEncoders.ToStringLiteral(value.Value, encoding, EffectiveSecurityHandler) : PdfEncoders.ToHexStringLiteral(value.Value, encoding, EffectiveSecurityHandler));
		WriteRaw(rawString);
		_lastCat = CharCat.Delimiter;
	}

	public void Write(PdfName value)
	{
		WriteSeparator(CharCat.Delimiter, '/');
		string text = value.Value;
		for (int i = 1; i < text.Length; i++)
		{
			if (text[i] > '~')
			{
				byte[] bytes = Encoding.UTF8.GetBytes(text);
				StringBuilder stringBuilder = new StringBuilder();
				byte[] array = bytes;
				foreach (byte value2 in array)
				{
					stringBuilder.Append((char)value2);
				}
				text = stringBuilder.ToString();
				break;
			}
		}
		StringBuilder stringBuilder2 = new StringBuilder("/");
		for (int k = 1; k < text.Length; k++)
		{
			char c = text[k];
			if (c > ' ')
			{
				switch (c)
				{
				default:
					if (c <= '~')
					{
						stringBuilder2.Append(c);
						continue;
					}
					break;
				case '#':
				case '%':
				case '(':
				case ')':
				case '/':
				case '<':
				case '>':
				case '[':
				case ']':
					break;
				}
			}
			stringBuilder2.AppendFormat("#{0:X2}", (int)c);
		}
		WriteRaw(stringBuilder2.ToString());
		_lastCat = CharCat.Character;
	}

	public void Write(PdfLiteral value)
	{
		WriteSeparator(CharCat.Character);
		WriteRaw(value.Value);
		_lastCat = CharCat.Character;
	}

	public void Write(PdfRectangle rect)
	{
		WriteSeparator(CharCat.Delimiter, '/');
		WriteRaw(PdfEncoders.Format("[{0:0.###} {1:0.###} {2:0.###} {3:0.###}]", rect.X1, rect.Y1, rect.X2, rect.Y2));
		_lastCat = CharCat.Delimiter;
	}

	public void Write(PdfReference iref)
	{
		WriteSeparator(CharCat.Character);
		WriteRaw(iref.ToString());
		_lastCat = CharCat.Character;
	}

	public void WriteDocString(string text, bool unicode)
	{
		WriteSeparator(CharCat.Delimiter);
		byte[] bytes = (unicode ? PdfEncoders.UnicodeEncoding.GetBytes(text) : PdfEncoders.DocEncoding.GetBytes(text));
		bytes = PdfEncoders.FormatStringLiteral(bytes, unicode, prefix: true, hex: false, EffectiveSecurityHandler);
		Write(bytes);
		_lastCat = CharCat.Delimiter;
	}

	public void WriteDocString(string text)
	{
		WriteSeparator(CharCat.Delimiter);
		byte[] bytes = PdfEncoders.DocEncoding.GetBytes(text);
		bytes = PdfEncoders.FormatStringLiteral(bytes, unicode: false, prefix: false, hex: false, EffectiveSecurityHandler);
		Write(bytes);
		_lastCat = CharCat.Delimiter;
	}

	public void WriteDocStringHex(string text)
	{
		WriteSeparator(CharCat.Delimiter);
		byte[] bytes = PdfEncoders.DocEncoding.GetBytes(text);
		bytes = PdfEncoders.FormatStringLiteral(bytes, unicode: false, prefix: false, hex: true, EffectiveSecurityHandler);
		_stream.Write(bytes, 0, bytes.Length);
		_lastCat = CharCat.Delimiter;
	}

	public void WriteBeginObject(PdfObject obj)
	{
		bool isIndirect = obj.IsIndirect;
		if (isIndirect)
		{
			WriteObjectAddress(obj);
			EffectiveSecurityHandler?.EnterObject(obj.ObjectID);
		}
		_stack.Add(new StackItem(obj));
		if (isIndirect)
		{
			if (obj is PdfArray)
			{
				WriteRaw("[\n");
			}
			else if (obj is PdfDictionary)
			{
				WriteRaw("<<\n");
			}
			_lastCat = CharCat.NewLine;
		}
		else if (obj is PdfArray)
		{
			WriteSeparator(CharCat.Delimiter);
			WriteRaw('[');
			_lastCat = CharCat.Delimiter;
		}
		else if (obj is PdfDictionary)
		{
			NewLine();
			WriteSeparator(CharCat.Delimiter);
			WriteRaw("<<\n");
			_lastCat = CharCat.NewLine;
		}
		if (_layout == PdfWriterLayout.Verbose)
		{
			IncreaseIndent();
		}
	}

	public void WriteEndObject()
	{
		int count = _stack.Count;
		StackItem stackItem = _stack[count - 1];
		_stack.RemoveAt(count - 1);
		PdfObject pdfObject = stackItem.Object;
		bool isIndirect = pdfObject.IsIndirect;
		if (isIndirect)
		{
			EffectiveSecurityHandler?.LeaveObject();
		}
		if (_layout == PdfWriterLayout.Verbose)
		{
			DecreaseIndent();
		}
		if (pdfObject is PdfArray)
		{
			if (isIndirect)
			{
				WriteRaw("\n]\n");
				_lastCat = CharCat.NewLine;
			}
			else
			{
				WriteRaw("]");
				_lastCat = CharCat.Delimiter;
			}
		}
		else if (pdfObject is PdfDictionary)
		{
			if (isIndirect)
			{
				if (!stackItem.HasStream)
				{
					WriteRaw((_lastCat == CharCat.NewLine) ? ">>\n" : " >>\n");
				}
			}
			else
			{
				WriteSeparator(CharCat.NewLine);
				WriteRaw(">>\n");
				_lastCat = CharCat.NewLine;
			}
		}
		if (isIndirect)
		{
			NewLine();
			WriteRaw("endobj\n");
			if (_layout == PdfWriterLayout.Verbose)
			{
				WriteRaw("%--------------------------------------------------------------------------------------------------\n");
			}
		}
	}

	public void WriteStream(PdfDictionary value, bool omitStream)
	{
		_stack[_stack.Count - 1].HasStream = true;
		WriteRaw((_lastCat == CharCat.NewLine) ? ">>\nstream\n" : " >>\nstream\n");
		if (omitStream)
		{
			WriteRaw("  «…stream content omitted…»\n");
		}
		else
		{
			byte[] value2 = value.Stream.Value;
			if (value2.Length != 0)
			{
				Write(value2);
			}
		}
		WriteRaw("\nendstream\n");
	}

	public void WriteRaw(string rawString)
	{
		if (!string.IsNullOrEmpty(rawString))
		{
			byte[] bytes = PdfEncoders.RawEncoding.GetBytes(rawString);
			_stream.Write(bytes, 0, bytes.Length);
			_lastCat = GetCategory((char)bytes[^1]);
		}
	}

	public void WriteRaw(char ch)
	{
		_stream.WriteByte((byte)ch);
		_lastCat = GetCategory(ch);
	}

	public void Write(byte[] bytes)
	{
		if (bytes != null && bytes.Length != 0)
		{
			_stream.Write(bytes, 0, bytes.Length);
			_lastCat = GetCategory((char)bytes[^1]);
		}
	}

	private void WriteObjectAddress(PdfObject value)
	{
		if (_layout == PdfWriterLayout.Verbose)
		{
			string text = value.Comment;
			if (!string.IsNullOrEmpty(text))
			{
				text = " -- " + value.Comment;
			}
			WriteRaw(FormattableString.Invariant($"{value.ObjectID.ObjectNumber} {value.ObjectID.GenerationNumber} obj   % {value.GetType().FullName}{text}\n"));
		}
		else
		{
			WriteRaw(FormattableString.Invariant($"{value.ObjectID.ObjectNumber} {value.ObjectID.GenerationNumber} obj\n"));
		}
	}

	public void WriteFileHeader(PdfDocument document)
	{
		StringBuilder stringBuilder = new StringBuilder("%PDF-");
		int version = document._version;
		stringBuilder.Append(FormattableString.Invariant($"{version / 10}.{version % 10}\n%ÓôÌá\n"));
		WriteRaw(stringBuilder.ToString());
		if (_layout == PdfWriterLayout.Verbose)
		{
			WriteRaw("% PDFsharp Version " + PdfSharpProductVersionInformation.Version + " (verbose mode)\n");
			_commentPosition = (int)_stream.Position + 2;
			WriteRaw("%                                                \n");
			WriteRaw("%                                                \n");
			WriteRaw("%                                                \n");
			WriteRaw("%                                                \n");
			WriteRaw("%                                                \n");
			WriteRaw("%--------------------------------------------------------------------------------------------------\n");
		}
	}

	public void WriteEof(PdfDocument document, long startxref)
	{
		WriteRaw("% Created with PDFsharp " + PdfSharpProductVersionInformation.SemanticVersion + " (" + Capabilities.Build.BuildName + ") under .NET " + Capabilities.Build.Framework + "\n");
		WriteRaw("startxref\n");
		WriteRaw(startxref.ToString(CultureInfo.InvariantCulture));
		WriteRaw("\n%%EOF\n");
		long position = _stream.Position;
		if (_layout == PdfWriterLayout.Verbose)
		{
			TimeSpan timeSpan = DateTime.Now - document._creation;
			_stream.Position = _commentPosition;
			WriteRaw(FormattableString.Invariant($"Creation date: {document._creation:G}"));
			_stream.Position = _commentPosition + 50;
			WriteRaw(FormattableString.Invariant($"Creation time: {timeSpan.TotalSeconds:0.000} seconds"));
			_stream.Position = _commentPosition + 100;
			WriteRaw(FormattableString.Invariant($"File size: {position:#,###} bytes"));
			_stream.Position = _commentPosition + 150;
			WriteRaw(FormattableString.Invariant($"Pages: {document.Pages.Count:#}"));
			_stream.Position = _commentPosition + 200;
			WriteRaw(FormattableString.Invariant($"Objects: {document.IrefTable.ObjectTable.Count:#,###}"));
		}
	}

	private void IncreaseIndent()
	{
		_writeIndent += _indent;
	}

	private void DecreaseIndent()
	{
		_writeIndent -= _indent;
	}

	private void WriteIndent()
	{
		WriteRaw(IndentBlanks);
	}

	private void WriteSeparator(CharCat cat, char ch = '\0')
	{
		switch (_lastCat)
		{
		case CharCat.NewLine:
			if (_layout == PdfWriterLayout.Verbose)
			{
				WriteIndent();
			}
			break;
		case CharCat.Character:
			if (_layout == PdfWriterLayout.Verbose)
			{
				_stream.WriteByte(32);
			}
			else if (cat == CharCat.Character)
			{
				_stream.WriteByte(32);
			}
			break;
		case CharCat.Delimiter:
			break;
		}
	}

	public void NewLine()
	{
		if (_lastCat != CharCat.NewLine)
		{
			WriteRaw('\n');
		}
	}

	private static CharCat GetCategory(char ch)
	{
		if (Lexer.IsDelimiter(ch))
		{
			return CharCat.Delimiter;
		}
		if (ch == '\n')
		{
			return CharCat.NewLine;
		}
		return CharCat.Character;
	}
}
