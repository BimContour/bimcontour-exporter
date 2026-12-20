using System;
using System.Diagnostics;
using PdfSharp.Drawing;

namespace PdfSharp.Fonts;

[DebuggerDisplay("{DebuggerDisplay}")]
internal class FontResolverInfo
{
	private const string KeySuffix = ":FRK";

	private string? _key;

	internal string Key => _key ?? (_key = FaceName.ToLowerInvariant() + "/" + (MustSimulateBold ? 'B' : 'b') + (MustSimulateItalic ? 'I' : 'i') + ":FRK");

	public string FaceName { get; }

	public bool MustSimulateBold { get; internal set; }

	public bool MustSimulateItalic { get; internal set; }

	public XStyleSimulations StyleSimulations => (XStyleSimulations)((MustSimulateBold ? 1 : 0) | (MustSimulateItalic ? 2 : 0));

	internal int CollectionNumber { get; }

	internal string DebuggerDisplay => "FontResolverInfo: '" + FaceName + "'," + (MustSimulateBold ? " simulate Bold" : "") + (MustSimulateItalic ? " simulate Italic" : "");

	public FontResolverInfo(string faceName)
		: this(faceName, false, false, 0)
	{
	}

	internal FontResolverInfo(string faceName, bool mustSimulateBold, bool mustSimulateItalic, int collectionNumber = 0)
	{
		if (string.IsNullOrEmpty(faceName))
		{
			throw new ArgumentNullException("faceName");
		}
		if (collectionNumber != 0)
		{
			throw new NotImplementedException("collectionNumber is not yet implemented and must be 0.");
		}
		FaceName = faceName;
		MustSimulateBold = mustSimulateBold;
		MustSimulateItalic = mustSimulateItalic;
		CollectionNumber = collectionNumber;
	}

	public FontResolverInfo(string faceName, bool mustSimulateBold, bool mustSimulateItalic)
		: this(faceName, mustSimulateBold, mustSimulateItalic, 0)
	{
	}

	public FontResolverInfo(string faceName, XStyleSimulations styleSimulations)
		: this(faceName, (styleSimulations & XStyleSimulations.BoldSimulation) == XStyleSimulations.BoldSimulation, (styleSimulations & XStyleSimulations.ItalicSimulation) == XStyleSimulations.ItalicSimulation, 0)
	{
	}
}
