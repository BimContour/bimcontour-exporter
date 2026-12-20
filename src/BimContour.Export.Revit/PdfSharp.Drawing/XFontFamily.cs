using System;
using PdfSharp.Fonts;
using PdfSharp.Fonts.OpenType;

namespace PdfSharp.Drawing;

internal sealed class XFontFamily
{
	internal FontFamilyInternal FamilyInternal;

	public string Name => FamilyInternal.Name;

	[Obsolete("Use platform API directly.")]
	public static XFontFamily[] Families
	{
		get
		{
			throw new InvalidOperationException("Obsolete and not implemented anymore.");
		}
	}

	public XFontFamily(string familyName)
	{
		FamilyInternal = FontFamilyInternal.GetOrCreateFromName(familyName, createPlatformObject: true);
	}

	internal XFontFamily(string familyName, bool createPlatformObjects)
	{
		FamilyInternal = FontFamilyInternal.GetOrCreateFromName(familyName, createPlatformObjects);
	}

	private XFontFamily(FontFamilyInternal fontFamilyInternal)
	{
		FamilyInternal = fontFamilyInternal;
	}

	internal static XFontFamily CreateFromName_not_used(string name, bool createPlatformFamily)
	{
		return new XFontFamily(name);
	}

	internal static XFontFamily GetOrCreateFontFamily(string name)
	{
		FontFamilyInternal fontFamilyInternal = FontFamilyCache.GetFamilyByName(name);
		if (fontFamilyInternal == null)
		{
			fontFamilyInternal = FontFamilyInternal.GetOrCreateFromName(name, createPlatformObject: false);
			fontFamilyInternal = FontFamilyCache.CacheOrGetFontFamily(fontFamilyInternal);
		}
		return new XFontFamily(fontFamilyInternal);
	}

	public int GetCellAscent(XFontStyleEx style)
	{
		return ((OpenTypeDescriptor)FontDescriptorCache.GetOrCreateDescriptor(Name, style)).Ascender;
	}

	public int GetCellDescent(XFontStyleEx style)
	{
		return ((OpenTypeDescriptor)FontDescriptorCache.GetOrCreateDescriptor(Name, style)).Descender;
	}

	public int GetEmHeight(XFontStyleEx style)
	{
		return ((OpenTypeDescriptor)FontDescriptorCache.GetOrCreateDescriptor(Name, style)).UnitsPerEm;
	}

	public int GetLineSpacing(XFontStyleEx style)
	{
		return ((OpenTypeDescriptor)FontDescriptorCache.GetOrCreateDescriptor(Name, style)).LineSpacing;
	}

	public bool IsStyleAvailable(XFontStyleEx style)
	{
		throw new InvalidOperationException("In CORE build it is the responsibility of the developer to provide all required font faces.");
	}

	[Obsolete("Use platform API directly.")]
	public static XFontFamily[] GetFamilies(XGraphics graphics)
	{
		throw new InvalidOperationException("Obsolete and not implemented anymore.");
	}
}
