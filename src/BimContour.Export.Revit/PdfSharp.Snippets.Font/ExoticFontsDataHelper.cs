using System.Reflection;
using PdfSharp.Quality;

namespace PdfSharp.Snippets.Font;

internal static class ExoticFontsDataHelper
{
	public static byte[] Oblivious => FontHelper.LoadFontData("PdfSharp.Snippets.assets.fonts.Oblivious.ttf", Assembly.GetExecutingAssembly());

	public static byte[] XFiles => FontHelper.LoadFontData("PdfSharp.Snippets.assets.fonts.xfiles.ttf", Assembly.GetExecutingAssembly());
}
