using System;
using System.IO;
using Microsoft.Extensions.Logging;
using PdfSharp.Drawing;
using PdfSharp.Logging;

namespace PdfSharp;

internal static class Capabilities
{
	public static class Build
	{
		public static string BuildName => "CORE";

		public static bool IsCoreBuild => true;

		public static bool IsGdiBuild => false;

		public static bool IsWpfBuild => false;

		public static string BuildTag => "-core";

		public static string Framework => "4.7";
	}

	public static class OperatingSystem
	{
		public static bool IsWindows => Environment.OSVersion.Platform == PlatformID.Win32NT;

		public static bool IsLinux => Environment.OSVersion.Platform == PlatformID.Unix;

		public static bool IsWsl2
		{
			get
			{
				if (IsLinux)
				{
					return Directory.Exists("/mnt/c/Windows");
				}
				return false;
			}
		}

		public static string OSAbbreviation => Environment.OSVersion.Platform switch
		{
			PlatformID.Win32NT => "WIN", 
			PlatformID.Unix => IsWsl2 ? "WSL" : "LNX", 
			PlatformID.MacOSX => "OSX", 
			_ => "XXX", 
		};

		private static bool IsLinuxWithUI => false;
	}

	public static class IsAvailable
	{
		public static bool GlyphsToPathFrom(XFontFamily family)
		{
			return false;
		}
	}

	public static class Action
	{
		public static FeatureNotAvailableBehavior GlyphsToPath { get; set; } = FeatureNotAvailableBehavior.LogError;

		public static FeatureNotAvailableBehavior PathOperations { get; set; } = FeatureNotAvailableBehavior.LogInformation;
	}

	public static class Compatibility
	{
		public static bool IgnoreErrorsOnDecryption { get; set; } = true;
	}

	public static class Features
	{
		public static class Font
		{
			public static class IsAvailable
			{
				public static bool GlyphsToPathFrom(XFontFamily family)
				{
					return false;
				}

				public static bool HasFontResolver(XFontFamily family)
				{
					return false;
				}
			}

			public static class Action
			{
				public static FeatureNotAvailableBehavior GlyphsToPath { get; set; }
			}
		}

		public static class Images
		{
			public static class IsAvailable
			{
				public static bool GlyphsToPathFrom(XFontFamily family)
				{
					return false;
				}

				public static bool HasFontResolver(XFontFamily family)
				{
					return false;
				}
			}

			public static class Action
			{
				public static FeatureNotAvailableBehavior GlyphsToPath { get; set; }
			}
		}

		public static class PdfFiles
		{
			public static class IsAvailable
			{
				public static bool GlyphsToPathFrom(XFontFamily family)
				{
					return false;
				}

				public static bool HasFontResolver(XFontFamily family)
				{
					return false;
				}
			}

			public static class Action
			{
				public static FeatureNotAvailableBehavior GlyphsToPath { get; set; }
			}
		}
	}

	static Capabilities()
	{
	}

	public static void ResetAll()
	{
		PdfSharpLogHost.Logger.LogInformation("All PDFsharp capability settings are about to be reset.");
		Action.GlyphsToPath = FeatureNotAvailableBehavior.SilentlyIgnore;
	}
}
