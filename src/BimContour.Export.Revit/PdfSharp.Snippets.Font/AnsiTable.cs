using System.Globalization;

namespace PdfSharp.Snippets.Font;

internal readonly struct AnsiTable(int number, char unicode, char ch, string description)
{
	public int Number => number;

	public string Hex => number.ToString("X2", CultureInfo.InvariantCulture);

	public char UnicodeValue => unicode;

	public string UnicodeText => $"U+{unicode:X4}";

	public char Char => ch;

	public string Description => description;
}
