using System;
using System.IO;

namespace PdfSharp.WPFonts;

internal static class FontDataHelper
{
	public static byte[] SegoeWPLight => LoadFontData("PdfSharp.WPFonts.Fonts.SegoeWP-Light.ttf");

	public static byte[] SegoeWPSemilight => LoadFontData("PdfSharp.WPFonts.Fonts.SegoeWP-Semilight.ttf");

	public static byte[] SegoeWP => LoadFontData("PdfSharp.WPFonts.Fonts.SegoeWP.ttf");

	public static byte[] SegoeWPSemibold => LoadFontData("PdfSharp.WPFonts.Fonts.SegoeWP-Semibold.ttf");

	public static byte[] SegoeWPBold => LoadFontData("PdfSharp.WPFonts.Fonts.SegoeWP-Bold.ttf");

	public static byte[] SegoeWPBlack => LoadFontData("PdfSharp.WPFonts.Fonts.SegoeWP-Black.ttf");

	private static byte[] LoadFontData(string name)
	{
		using Stream stream = typeof(FontDataHelper).Assembly.GetManifestResourceStream(name);
		if (stream == null)
		{
			throw new ArgumentException("No resource named '" + name + "'.");
		}
		int num = (int)stream.Length;
		byte[] array = new byte[num];
		stream.Read(array, 0, num);
		return array;
	}
}
