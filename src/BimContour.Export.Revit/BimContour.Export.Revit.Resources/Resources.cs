using System;
using System.Collections.Concurrent;
using System.Drawing;
using System.IO;

namespace BimContour.Export.Revit.Resources;

internal static class Resources
{
	private const string ResourcePrefix = "BimContour.Export.Revit.Resources.Images.";

	private static readonly ConcurrentDictionary<string, Bitmap> Cache = new ConcurrentDictionary<string, Bitmap>(StringComparer.Ordinal);

	internal static Bitmap BatchSendingLarge => Load("BatchSendingLarge");

	internal static Bitmap CancelLoginLarge => Load("CancelLoginLarge");

	internal static Bitmap DowloadMsiLarge => Load("DowloadMsiLarge");

	internal static Bitmap ImportCCLarge => Load("ImportCCLarge");

	internal static Bitmap ImportCollisionsLarge => Load("ImportCollisionsLarge");

	internal static Bitmap ImportElementErrorsLarge => Load("ImportElementErrorsLarge");

	internal static Bitmap LoginLarge => Load("LoginLarge");

	internal static Bitmap LogoutLarge => Load("LogoutLarge");

	internal static Bitmap SelectCompanyLarge => Load("SelectCompanyLarge");

	internal static Bitmap SendDataLarge => Load("SendDataLarge");

	internal static Bitmap SendDataWithDetailsLarge => Load("SendDataWithDetailsLarge");

	internal static Bitmap SettingsButtonLarge => Load("SettingsButtonLarge");

	internal static Bitmap SwitchEnvLarge => Load("SwitchEnvLarge");

	internal static Bitmap SwitchLanguageLarge => Load("SwitchLanguageLarge");

	internal static Bitmap UpdateDataLarge => Load("UpdateDataLarge");

	private static Bitmap Load(string name)
	{
		return Cache.GetOrAdd(name, (string key) =>
		{
			string text = "BimContour.Export.Revit.Resources.Images." + key + ".png";
			using Stream stream = typeof(Resources).Assembly.GetManifestResourceStream(text);
			if (stream == null)
			{
				throw new InvalidOperationException("Missing embedded ribbon icon '" + text + "'.");
			}
			using MemoryStream memoryStream = new MemoryStream();
			stream.CopyTo(memoryStream);
			memoryStream.Position = 0L;
			using Image original = Image.FromStream(memoryStream);
			return new Bitmap(original);
		});
	}
}
