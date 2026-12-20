using PdfSharp.Drawing;
using PdfSharp.Internal;

namespace PdfSharp.Fonts.OpenType;

internal class FontDescriptor
{
	internal readonly int GlobalVersion = Globals.Global.Version;

	public string Key { get; }

	public string FontName2 { get; set; }

	public string Weight { get; private set; }

	public virtual bool IsBoldFace => false;

	public float ItalicAngle { get; protected set; }

	public virtual bool IsItalicFace => false;

	public int XMin { get; protected set; }

	public int YMin { get; protected set; }

	public int XMax { get; protected set; }

	public int YMax { get; protected set; }

	public bool IsFixedPitch { get; set; }

	public int UnderlinePosition { get; protected set; }

	public int UnderlineThickness { get; protected set; }

	public int StrikeoutPosition { get; protected set; }

	public int StrikeoutSize { get; protected set; }

	public string Version { get; private set; }

	public string EncodingScheme { get; private set; }

	public int UnitsPerEm { get; protected set; }

	public int CapHeight { get; protected set; }

	public int XHeight { get; protected set; }

	public int Ascender { get; protected set; }

	public int Descender { get; protected set; }

	public int Leading { get; protected set; }

	public int Flags { get; private set; }

	public int StemV { get; protected set; }

	public int LineSpacing { get; protected set; }

	protected FontDescriptor(string key)
	{
		Key = key;
	}

	internal static string ComputeFdKey(string name, XFontStyleEx style)
	{
		return ComputeFdKey(name, (style & XFontStyleEx.Bold) != 0, (style & XFontStyleEx.Italic) != 0);
	}

	internal static string ComputeFdKey(string name, bool isBold, bool isItalic)
	{
		name = name.ToLowerInvariant();
		if (!isBold)
		{
			if (!isItalic)
			{
				return name + "/";
			}
			if (isItalic)
			{
				return name + "/i";
			}
		}
		else if (!isItalic)
		{
			return name + "/b";
		}
		return name + "/bi";
	}
}
