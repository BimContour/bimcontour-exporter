using System;
using Microsoft.Extensions.Logging;
using PdfSharp.Diagnostics;
using PdfSharp.Fonts.OpenType;
using PdfSharp.Internal;
using PdfSharp.Logging;
using PdfSharp.Pdf;

namespace PdfSharp.Fonts;

internal static class GlobalFontSettings
{
	[Obsolete("DefaultFontName is deprecated. Do not use it anymore. Use Arial instead.")]
	public const string DefaultFontName_ = "PlatformDefault";

	public static IFontResolver? FontResolver
	{
		get
		{
			return Globals.Global.Fonts.FontResolver;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value", "You cannot remove the font resolver.");
			}
			ref IFontResolver fontResolver = ref Globals.Global.Fonts.FontResolver;
			try
			{
				Lock.EnterFontFactory();
				SetFontResolver(value, ref fontResolver);
			}
			finally
			{
				Lock.ExitFontFactory();
			}
		}
	}

	public static IFontResolver? FallbackFontResolver
	{
		get
		{
			return Globals.Global.Fonts.FallbackFontResolver;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value", "You cannot remove the fallback font resolver.");
			}
			ref IFontResolver fallbackFontResolver = ref Globals.Global.Fonts.FallbackFontResolver;
			try
			{
				Lock.EnterFontFactory();
				SetFontResolver(value, ref fallbackFontResolver);
			}
			finally
			{
				Lock.ExitFontFactory();
			}
		}
	}

	public static PdfFontEncoding DefaultFontEncoding
	{
		get
		{
			if (!Globals.Global.Fonts.FontEncodingInitialized)
			{
				DefaultFontEncoding = PdfFontEncoding.Automatic;
			}
			return Globals.Global.Fonts.FontEncoding;
		}
		set
		{
			try
			{
				Lock.EnterFontFactory();
				if (Globals.Global.Fonts.FontEncodingInitialized)
				{
					if (Globals.Global.Fonts.FontEncoding != value)
					{
						throw new InvalidOperationException("Must not change DefaultFontEncoding after is was set once.");
					}
				}
				else
				{
					Globals.Global.Fonts.FontEncoding = value;
					Globals.Global.Fonts.FontEncodingInitialized = true;
				}
			}
			finally
			{
				Lock.ExitFontFactory();
			}
		}
	}

	private static void SetFontResolver(IFontResolver value, ref IFontResolver? location)
	{
		if (value == location)
		{
			PdfSharpLogHost.Logger.LogWarning("Setting the same font resolver twice is ignored.");
			return;
		}
		if (location != null && (object)value.GetType() == location.GetType())
		{
			PdfSharpLogHost.Logger.LogWarning("Setting another instance of the same type of a font resolver is ignored.");
			return;
		}
		if (FontFactory.HasFontSources)
		{
			throw new InvalidOperationException("You must not change font resolver after is was once used.");
		}
		location = value;
	}

	[Obsolete("Not yet implemented.")]
	private static void AddFontResolver(IFontResolverMarker fontResolver)
	{
		if (!(fontResolver is IFontResolver))
		{
			if (!(fontResolver is IFontResolver2))
			{
				throw new ArgumentException("Not a valid font resolver.");
			}
			int num = 8;
		}
		else
		{
			int num = 7;
		}
		throw new NotImplementedException();
	}

	internal static void ResetAll(bool calledFromResetFontManagement = false)
	{
		if (calledFromResetFontManagement)
		{
			PdfSharpLogHost.Logger.LogInformation("PDFsharp font management is about to be reset.");
		}
		Globals.Global.Fonts.FontResolver = null;
		Globals.Global.Fonts.FallbackFontResolver = null;
		GlyphTypefaceCache.Reset();
		FontDescriptorCache.Reset();
		FontFactory.Reset();
		FontFamilyCache.Reset();
		OpenTypeFontFaceCache.Reset();
	}

	public static void ResetFontManagement()
	{
		PdfSharpCore.ResetFontManagement();
	}

	internal static void Reset()
	{
		Globals.Global.Fonts.FontResolver = null;
		Globals.Global.Fonts.FallbackFontResolver = null;
	}
}
