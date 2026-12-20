using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using PdfSharp.Fonts;
using PdfSharp.Fonts.Internal;
using PdfSharp.Fonts.OpenType;
using PdfSharp.Pdf;
using PdfSharp.Pdf.Advanced;

namespace PdfSharp.Drawing;

[DebuggerDisplay("{DebuggerDisplay}")]
internal sealed class XFont
{
	private readonly double _emSize;

	private readonly XFontStyleEx _style;

	private bool _isVertical;

	private XPdfFontOptions _pdfOptions;

	private int _cellSpace;

	private XFontMetrics _fontMetrics;

	private string _familyName = "";

	[Browsable(false)]
	public XFontFamily FontFamily => GlyphTypeface.FontFamily;

	public string Name => GlyphTypeface.FontFamily.Name;

	internal string FaceName => GlyphTypeface.FaceName;

	public double Size => _emSize;

	[Browsable(false)]
	public XFontStyleEx Style => _style;

	public bool Bold => (_style & XFontStyleEx.Bold) == XFontStyleEx.Bold;

	public bool Italic => (_style & XFontStyleEx.Italic) == XFontStyleEx.Italic;

	public bool Strikeout => (_style & XFontStyleEx.Strikeout) == XFontStyleEx.Strikeout;

	public bool Underline => (_style & XFontStyleEx.Underline) == XFontStyleEx.Underline;

	internal bool IsVertical
	{
		get
		{
			return _isVertical;
		}
		set
		{
			_isVertical = value;
		}
	}

	public bool IsSymbolFont => OpenTypeDescriptor.IsSymbolFont;

	public XPdfFontOptions PdfOptions => _pdfOptions ?? (_pdfOptions = new XPdfFontOptions());

	internal bool UnicodeEncoding
	{
		get
		{
			XPdfFontOptions pdfOptions = _pdfOptions;
			if (pdfOptions != null)
			{
				return pdfOptions.FontEncoding == PdfFontEncoding.Unicode;
			}
			return false;
		}
	}

	internal bool AnsiEncoding
	{
		get
		{
			XPdfFontOptions pdfOptions = _pdfOptions;
			if (pdfOptions != null)
			{
				return pdfOptions.FontEncoding == PdfFontEncoding.WinAnsi;
			}
			return false;
		}
	}

	internal bool AutoEncoding
	{
		get
		{
			XPdfFontOptions pdfOptions = _pdfOptions;
			if (pdfOptions != null)
			{
				return pdfOptions.FontEncoding == PdfFontEncoding.Automatic;
			}
			return false;
		}
	}

	internal FontType FontTypeFromUnicodeFlag
	{
		get
		{
			if (!UnicodeEncoding)
			{
				if (!AnsiEncoding)
				{
					throw new InvalidOperationException("Font type must be Unicode or WinAnsi encoding.");
				}
				return FontType.TrueTypeWinAnsi;
			}
			return FontType.Type0Unicode;
		}
	}

	public int CellSpace
	{
		get
		{
			return _cellSpace;
		}
		internal set
		{
			_cellSpace = value;
		}
	}

	public int CellAscent { get; internal set; }

	public int CellDescent { get; internal set; }

	public XFontMetrics Metrics => _fontMetrics;

	[Browsable(false)]
	public int Height => (int)Math.Ceiling(GetHeight());

	internal XGlyphTypeface GlyphTypeface { get; private set; }

	internal OpenTypeDescriptor OpenTypeDescriptor { get; private set; }

	internal string FamilyName => _familyName;

	internal int UnitsPerEm { get; private set; }

	internal bool OverrideStyleSimulations { get; set; }

	internal XStyleSimulations StyleSimulations { get; set; }

	internal string? PdfFontSelector { get; set; }

	private string DebuggerDisplay => FormattableString.Invariant(FormattableStringFactory.Create("font=('{0}' {1:0.##}{2}{3} {4})", Name, Size, Bold ? " bold" : "", Italic ? " italic" : "", GlyphTypeface.StyleSimulations));

	public XFont(string familyName, double emSize)
		: this(familyName, emSize, XFontStyleEx.Regular, new XPdfFontOptions(GlobalFontSettings.DefaultFontEncoding))
	{
	}

	public XFont(string familyName, double emSize, XFontStyleEx style)
		: this(familyName, emSize, style, new XPdfFontOptions(GlobalFontSettings.DefaultFontEncoding))
	{
	}

	public XFont(string familyName, double emSize, XFontStyleEx style, XPdfFontOptions pdfOptions)
	{
		_familyName = familyName;
		_emSize = emSize;
		_style = style;
		_pdfOptions = pdfOptions;
		Initialize();
	}

	internal XFont(string familyName, double emSize, XFontStyleEx style, XPdfFontOptions pdfOptions, XStyleSimulations styleSimulations)
	{
		_familyName = familyName;
		_emSize = emSize;
		_style = style;
		_pdfOptions = pdfOptions;
		OverrideStyleSimulations = true;
		StyleSimulations = styleSimulations;
		Initialize();
	}

	[Obsolete("Not yet implemented.")]
	public XFont(string familyName, double emSize, XFontStyle style, XFontWeight weight, XFontStretch fontStretch, XPdfFontOptions? pdfOptions = null, XStyleSimulations? styleSimulations = null)
	{
		throw new NotImplementedException("XFont");
	}

	[Obsolete("Not yet implemented.")]
	public XFont(XTypeface typeface, double emSize, XPdfFontOptions? pdfOptions = null, XStyleSimulations? styleSimulations = null)
	{
		throw new NotImplementedException("XFont");
	}

	public XFont(XGlyphTypeface glyphTypeface, double emSize, XPdfFontOptions? pdfOptions = null, XStyleSimulations? styleSimulations = null)
	{
		GlyphTypeface = glyphTypeface;
		_familyName = glyphTypeface.FamilyName;
		_emSize = emSize;
		_style = (XFontStyleEx)((glyphTypeface.IsBold ? 1 : 0) | (glyphTypeface.IsItalic ? 2 : 0));
		_pdfOptions = pdfOptions ?? new XPdfFontOptions(GlobalFontSettings.DefaultFontEncoding);
		OverrideStyleSimulations = styleSimulations.HasValue && styleSimulations != XStyleSimulations.None;
		StyleSimulations = styleSimulations.GetValueOrDefault();
		Initialize();
	}

	private void Initialize()
	{
		FontResolvingOptions fontResolvingOptions = (OverrideStyleSimulations ? new FontResolvingOptions(_style, StyleSimulations) : new FontResolvingOptions(_style));
		if (GlyphTypeface == null)
		{
			GlyphTypeface = XGlyphTypeface.GetOrCreateFrom(_familyName, fontResolvingOptions);
			GlyphTypeface.FontFace.SetFontEmbedding(_pdfOptions.FontEmbedding);
		}
		CreateDescriptorAndInitializeFontMetrics();
	}

	private void CreateDescriptorAndInitializeFontMetrics()
	{
		OpenTypeDescriptor = (OpenTypeDescriptor)FontDescriptorCache.GetOrCreateDescriptorFor(this);
		_fontMetrics = new XFontMetrics(OpenTypeDescriptor.FontName2, OpenTypeDescriptor.UnitsPerEm, OpenTypeDescriptor.Ascender, OpenTypeDescriptor.Descender, OpenTypeDescriptor.Leading, OpenTypeDescriptor.LineSpacing, OpenTypeDescriptor.CapHeight, OpenTypeDescriptor.XHeight, OpenTypeDescriptor.StemV, 0, 0, 0, OpenTypeDescriptor.UnderlinePosition, OpenTypeDescriptor.UnderlineThickness, OpenTypeDescriptor.StrikeoutPosition, OpenTypeDescriptor.StrikeoutSize);
		_ = Metrics;
		UnitsPerEm = OpenTypeDescriptor.UnitsPerEm;
		CellAscent = OpenTypeDescriptor.Ascender;
		CellDescent = OpenTypeDescriptor.Descender;
		CellSpace = OpenTypeDescriptor.LineSpacing;
	}

	public double GetHeight()
	{
		return (double)CellSpace * _emSize / (double)UnitsPerEm;
	}

	[Obsolete("Use GetHeight() without parameter.")]
	public double GetHeight(XGraphics graphics)
	{
		throw new InvalidOperationException("Honestly: Use GetHeight() without parameter!");
	}

	internal void CheckVersion()
	{
		GlyphTypeface.CheckVersion();
	}
}
