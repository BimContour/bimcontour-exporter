using System.Diagnostics;
using System.Globalization;
using PdfSharp.Internal;

namespace PdfSharp.Fonts;

[DebuggerDisplay("{DebuggerDisplay}")]
internal sealed class FontFamilyInternal
{
	private readonly string _sourceName;

	private readonly string _name;

	public string SourceName => _sourceName;

	public string Name => _name;

	internal string DebuggerDisplay => string.Format(CultureInfo.InvariantCulture, "FontFamily: '{0}'", Name);

	private FontFamilyInternal(string familyName, bool createPlatformObjects)
	{
		_sourceName = (_name = familyName);
	}

	internal static FontFamilyInternal GetOrCreateFromName(string familyName, bool createPlatformObject)
	{
		try
		{
			Lock.EnterFontFactory();
			FontFamilyInternal fontFamilyInternal = FontFamilyCache.GetFamilyByName(familyName);
			if (fontFamilyInternal == null)
			{
				fontFamilyInternal = new FontFamilyInternal(familyName, createPlatformObject);
				fontFamilyInternal = FontFamilyCache.CacheOrGetFontFamily(fontFamilyInternal);
			}
			return fontFamilyInternal;
		}
		finally
		{
			Lock.ExitFontFactory();
		}
	}
}
