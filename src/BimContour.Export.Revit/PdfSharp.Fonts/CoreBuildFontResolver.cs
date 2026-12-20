using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;

namespace PdfSharp.Fonts;

internal class CoreBuildFontResolver : IFontResolver, IFontResolverMarker
{
	private class TypefaceInfo
	{
		[Flags]
		public enum FontSimulation
		{
			None = 0,
			Bold = 1,
			Italic = 2,
			Both = Bold | Italic
		}

		public string FontFaceName { get; set; }

		public FontSimulation Simulation { get; set; }

		public string WindowsFileName { get; set; }

		public string LinuxFileName { get; set; }

		public string[] LinuxSubstituteFaceNames { get; set; }

		internal TypefaceInfo(string fontFaceName, FontSimulation fontSimulation, string windowsFileName, string linuxFileName = null, params string[] linuxSubstituteFaceNames)
		{
			FontFaceName = fontFaceName;
			Simulation = fontSimulation;
			WindowsFileName = windowsFileName;
			LinuxFileName = linuxFileName;
			LinuxSubstituteFaceNames = linuxSubstituteFaceNames;
		}
	}

	private static readonly List<TypefaceInfo> TypefaceInfos;

	private bool? _isWindows;

	private bool? _isLinux;

	private static readonly List<string> WindowsFontLocations;

	private static readonly List<string> LinuxFontLocations;

	static CoreBuildFontResolver()
	{
		TypefaceInfos = new List<TypefaceInfo>(55)
		{
			new TypefaceInfo("Arial", TypefaceInfo.FontSimulation.None, "arial", "Arial", "FreeSans"),
			new TypefaceInfo("Arial Black", TypefaceInfo.FontSimulation.None, "ariblk", "Arial-Black"),
			new TypefaceInfo("Arial Bold", TypefaceInfo.FontSimulation.None, "arialbd", "Arial-Bold", "FreeSansBold"),
			new TypefaceInfo("Arial Italic", TypefaceInfo.FontSimulation.None, "ariali", "Arial-Italic", "FreeSansOblique"),
			new TypefaceInfo("Arial Bold Italic", TypefaceInfo.FontSimulation.None, "arialbi", "Arial-BoldItalic", "FreeSansBoldOblique"),
			new TypefaceInfo("Times New Roman", TypefaceInfo.FontSimulation.None, "times", "TimesNewRoman", "FreeSerif"),
			new TypefaceInfo("Times New Roman Bold", TypefaceInfo.FontSimulation.None, "timesbd", "TimesNewRoman-Bold", "FreeSerifBold"),
			new TypefaceInfo("Times New Roman Italic", TypefaceInfo.FontSimulation.None, "timesi", "TimesNewRoman-Italic", "FreeSerifItalic"),
			new TypefaceInfo("Times New Roman Bold Italic", TypefaceInfo.FontSimulation.None, "timesbi", "TimesNewRoman-BoldItalic", "FreeSerifBoldItalic"),
			new TypefaceInfo("Courier New", TypefaceInfo.FontSimulation.None, "cour", "Courier-Bold", "DejaVu Sans Mono", "Bitstream Vera Sans Mono", "FreeMono"),
			new TypefaceInfo("Courier New Bold", TypefaceInfo.FontSimulation.None, "courbd", "CourierNew-Bold", "DejaVu Sans Mono Bold", "Bitstream Vera Sans Mono Bold", "FreeMonoBold"),
			new TypefaceInfo("Courier New Italic", TypefaceInfo.FontSimulation.None, "couri", "CourierNew-Italic", "DejaVu Sans Mono Oblique", "Bitstream Vera Sans Mono Italic", "FreeMonoOblique"),
			new TypefaceInfo("Courier New Bold Italic", TypefaceInfo.FontSimulation.None, "courbi", "CourierNew-BoldItalic", "DejaVu Sans Mono Bold Oblique", "Bitstream Vera Sans Mono Bold Italic", "FreeMonoBoldOblique"),
			new TypefaceInfo("Verdana", TypefaceInfo.FontSimulation.None, "verdana", "Verdana", "DejaVu Sans", "Bitstream Vera Sans", "FreeSans"),
			new TypefaceInfo("Verdana Bold", TypefaceInfo.FontSimulation.None, "verdanab", "Verdana-Bold", "DejaVu Sans Bold", "Bitstream Vera Sans Bold", "FreeSansBold"),
			new TypefaceInfo("Verdana Italic", TypefaceInfo.FontSimulation.None, "verdanai", "Verdana-Italic", "DejaVu Sans Oblique", "Bitstream Vera Sans Italic", "FreeSansOblique"),
			new TypefaceInfo("Verdana Bold Italic", TypefaceInfo.FontSimulation.None, "verdanaz", "Verdana-BoldItalic", "DejaVu Sans Bold Oblique", "Bitstream Vera Sans Bold Italic", "FreeSansBoldOblique"),
			new TypefaceInfo("Lucida Console", TypefaceInfo.FontSimulation.None, "lucon", "LucidaConsole", "DejaVu Sans Mono"),
			new TypefaceInfo("Lucida Console Bold", TypefaceInfo.FontSimulation.Bold, "lucon", "LucidaConsole", "DejaVu Sans Mono"),
			new TypefaceInfo("Lucida Console Italic", TypefaceInfo.FontSimulation.Italic, "lucon", "LucidaConsole", "DejaVu Sans Mono"),
			new TypefaceInfo("Lucida Console Bold Italic", TypefaceInfo.FontSimulation.Both, "lucon", "LucidaConsole", "DejaVu Sans Mono"),
			new TypefaceInfo("Symbol", TypefaceInfo.FontSimulation.None, "symbol", "", "Noto Sans Symbols Regular"),
			new TypefaceInfo("Symbol Bold", TypefaceInfo.FontSimulation.Bold, "symbol", "", "Noto Sans Symbols Regular"),
			new TypefaceInfo("Symbol Italic", TypefaceInfo.FontSimulation.Italic, "symbol", "", "Noto Sans Symbols Regular"),
			new TypefaceInfo("Symbol Bold Italic", TypefaceInfo.FontSimulation.Both, "symbol", "", "Noto Sans Symbols Regular"),
			new TypefaceInfo("DejaVu Sans", TypefaceInfo.FontSimulation.None, "DejaVuSans", null),
			new TypefaceInfo("DejaVu Sans Bold", TypefaceInfo.FontSimulation.None, "DejaVuSans-Bold", null),
			new TypefaceInfo("DejaVu Sans Oblique", TypefaceInfo.FontSimulation.None, "DejaVuSans-Oblique", null),
			new TypefaceInfo("DejaVu Sans Bold Oblique", TypefaceInfo.FontSimulation.None, "DejaVuSans-BoldOblique", null),
			new TypefaceInfo("DejaVu Sans Mono", TypefaceInfo.FontSimulation.None, "DejaVuSansMono", null),
			new TypefaceInfo("DejaVu Sans Mono Bold", TypefaceInfo.FontSimulation.None, "DejaVuSansMono-Bold", null),
			new TypefaceInfo("DejaVu Sans Mono Oblique", TypefaceInfo.FontSimulation.None, "DejaVuSansMono-Oblique", null),
			new TypefaceInfo("DejaVu Sans Mono Bold Oblique", TypefaceInfo.FontSimulation.None, "DejaVuSansMono-BoldOblique", null),
			new TypefaceInfo("FreeSans", TypefaceInfo.FontSimulation.None, "FreeSans", null),
			new TypefaceInfo("FreeSansBold", TypefaceInfo.FontSimulation.None, "FreeSansBold", null),
			new TypefaceInfo("FreeSansOblique", TypefaceInfo.FontSimulation.None, "FreeSansOblique", null),
			new TypefaceInfo("FreeSansBoldOblique", TypefaceInfo.FontSimulation.None, "FreeSansBoldOblique", null),
			new TypefaceInfo("FreeMono", TypefaceInfo.FontSimulation.None, "FreeMono", null),
			new TypefaceInfo("FreeMonoBold", TypefaceInfo.FontSimulation.None, "FreeMonoBold", null),
			new TypefaceInfo("FreeMonoOblique", TypefaceInfo.FontSimulation.None, "FreeMonoOblique", null),
			new TypefaceInfo("FreeMonoBoldOblique", TypefaceInfo.FontSimulation.None, "FreeMonoBoldOblique", null),
			new TypefaceInfo("FreeSerif", TypefaceInfo.FontSimulation.None, "FreeSerif", null),
			new TypefaceInfo("FreeSerifBold", TypefaceInfo.FontSimulation.None, "FreeSerifBold", null),
			new TypefaceInfo("FreeSerifItalic", TypefaceInfo.FontSimulation.None, "FreeSerifItalic", null),
			new TypefaceInfo("FreeSerifBoldItalic", TypefaceInfo.FontSimulation.None, "FreeSerifBoldItalic", null),
			new TypefaceInfo("Bitstream Vera Sans", TypefaceInfo.FontSimulation.None, "Vera", null),
			new TypefaceInfo("Bitstream Vera Sans Bold", TypefaceInfo.FontSimulation.None, "VeraBd", null),
			new TypefaceInfo("Bitstream Vera Sans Italic", TypefaceInfo.FontSimulation.None, "VeraIt", null),
			new TypefaceInfo("Bitstream Vera Sans Bold Italic", TypefaceInfo.FontSimulation.None, "VeraBI", null),
			new TypefaceInfo("Bitstream Vera Sans Mono", TypefaceInfo.FontSimulation.None, "VeraMono", null),
			new TypefaceInfo("Bitstream Vera Sans Mono Bold", TypefaceInfo.FontSimulation.None, "VeraMoBd", null),
			new TypefaceInfo("Bitstream Vera Sans Mono Italic", TypefaceInfo.FontSimulation.None, "VeraMoIt", null),
			new TypefaceInfo("Bitstream Vera Sans Mono Bold Italic", TypefaceInfo.FontSimulation.None, "VeraMoBI", null),
			new TypefaceInfo("Noto Sans Symbols Regular", TypefaceInfo.FontSimulation.None, "NotoSansSymbols-Regular", null),
			new TypefaceInfo("Noto Sans Symbols Bold", TypefaceInfo.FontSimulation.None, "NotoSansSymbols-Bold", null)
		};
		WindowsFontLocations = new List<string>(2)
		{
			"C:\\Windows\\Fonts",
			Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Microsoft\\Windows\\Fonts")
		};
		LinuxFontLocations = new List<string>(6)
		{
			"/mnt/c/Windows/Fonts",
			"/usr/share/fonts",
			"/usr/share/X11/fonts",
			"/usr/X11R6/lib/X11/fonts",
			Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".fonts"),
			Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".local/share/fonts")
		};
		string environmentVariable = Environment.GetEnvironmentVariable("FONTCONFIG_PATH");
		if (environmentVariable != null && !LinuxFontLocations.Contains(environmentVariable))
		{
			LinuxFontLocations.Add(environmentVariable);
		}
	}

	public FontResolverInfo? ResolveTypeface(string familyName, bool isBold, bool isItalic)
	{
		IEnumerable<TypefaceInfo> source = TypefaceInfos.Where((TypefaceInfo f) => f.FontFaceName.StartsWith(familyName, StringComparison.OrdinalIgnoreCase));
		TypefaceInfos.FirstOrDefault();
		if (isBold)
		{
			source = source.Where((TypefaceInfo f) => _003C060d67eb_002D6b7c_002D4452_002D9a56_002D937aa72bb541_003EStringExtensions.Contains(f.FontFaceName, "bold", StringComparison.OrdinalIgnoreCase) || _003C060d67eb_002D6b7c_002D4452_002D9a56_002D937aa72bb541_003EStringExtensions.Contains(f.FontFaceName, "heavy", StringComparison.OrdinalIgnoreCase));
		}
		if (isItalic)
		{
			source = source.Where((TypefaceInfo f) => _003C060d67eb_002D6b7c_002D4452_002D9a56_002D937aa72bb541_003EStringExtensions.Contains(f.FontFaceName, "italic", StringComparison.OrdinalIgnoreCase) || _003C060d67eb_002D6b7c_002D4452_002D9a56_002D937aa72bb541_003EStringExtensions.Contains(f.FontFaceName, "oblique", StringComparison.OrdinalIgnoreCase));
		}
		TypefaceInfo typefaceInfo = source.FirstOrDefault();
		if (typefaceInfo != null)
		{
			return new PlatformFontResolverInfo(typefaceInfo.WindowsFileName, (typefaceInfo.Simulation & TypefaceInfo.FontSimulation.Bold) != 0, (typefaceInfo.Simulation & TypefaceInfo.FontSimulation.Italic) != 0);
		}
		return null;
	}

	public byte[]? GetFont(string faceName)
	{
		if (!_isWindows.HasValue)
		{
			_isWindows = RuntimeInformation.IsOSPlatform(OSPlatform.Windows);
		}
		if (!_isLinux.HasValue)
		{
			_isLinux = RuntimeInformation.IsOSPlatform(OSPlatform.Linux);
		}
		if (_isWindows.Value)
		{
			return GetWindowsFontFace(faceName);
		}
		if (_isLinux.Value)
		{
			return GetLinuxFontFace(faceName);
		}
		return GetWindowsFontFace(faceName);
	}

	private byte[]? GetWindowsFontFace(string faceName)
	{
		foreach (string windowsFontLocation in WindowsFontLocations)
		{
			string path = Path.Combine(windowsFontLocation, faceName + ".ttf");
			if (File.Exists(path))
			{
				return File.ReadAllBytes(path);
			}
		}
		return null;
	}

	private byte[]? GetLinuxFontFace(string faceName)
	{
		foreach (string linuxFontLocation in LinuxFontLocations)
		{
			if (Directory.Exists(linuxFontLocation))
			{
				string text = FindFileRecursive(linuxFontLocation, faceName);
				if (text != null && File.Exists(text))
				{
					return File.ReadAllBytes(text);
				}
			}
		}
		return null;
	}

	private string? FindFileRecursive(string basePath, string faceName)
	{
		string[] array = FaceNameToFilenameCandidates(faceName);
		foreach (string item in Directory.GetFiles(basePath).Select(Path.GetFileName))
		{
			string[] array2 = array;
			foreach (string text in array2)
			{
				if (!string.IsNullOrEmpty(item) && item.Equals(text, StringComparison.OrdinalIgnoreCase))
				{
					return Path.Combine(basePath, text);
				}
			}
		}
		foreach (string item2 in Directory.GetDirectories(basePath).Select(Path.GetFileName))
		{
			if (!string.IsNullOrEmpty(item2))
			{
				string text2 = FindFileRecursive(Path.Combine(basePath, item2), faceName);
				if (text2 != null)
				{
					return text2;
				}
			}
		}
		return null;
	}

	private string[] FaceNameToFilenameCandidates(string faceName)
	{
		List<string> list = new List<string> { faceName + ".ttf" };
		TypefaceInfo typefaceInfo = TypefaceInfos.FirstOrDefault((TypefaceInfo f) => f.WindowsFileName == faceName);
		if (typefaceInfo == null)
		{
			return list.ToArray();
		}
		if (!string.IsNullOrEmpty(typefaceInfo.LinuxFileName))
		{
			list.Add(typefaceInfo.LinuxFileName + ".ttf");
		}
		list.Add(typefaceInfo.FontFaceName + ".ttf");
		string[] linuxSubstituteFaceNames = typefaceInfo.LinuxSubstituteFaceNames;
		foreach (string replacement in linuxSubstituteFaceNames)
		{
			TypefaceInfo typefaceInfo2 = TypefaceInfos.FirstOrDefault((TypefaceInfo f) => f.FontFaceName == replacement);
			if (typefaceInfo2 != null)
			{
				list.Add(typefaceInfo2.FontFaceName + ".ttf");
				if (!string.IsNullOrEmpty(typefaceInfo2.WindowsFileName))
				{
					list.Add(typefaceInfo2.WindowsFileName + ".ttf");
				}
				if (!string.IsNullOrEmpty(typefaceInfo2.LinuxFileName))
				{
					list.Add(typefaceInfo2.LinuxFileName + ".ttf");
				}
			}
		}
		return list.ToArray();
	}
}
