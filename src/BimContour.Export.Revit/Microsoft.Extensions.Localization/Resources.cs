using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace Microsoft.Extensions.Localization;

internal static class Resources
{
	private static ResourceManager s_resourceManager;

	internal static ResourceManager ResourceManager => s_resourceManager ?? (s_resourceManager = new ResourceManager(typeof(Resources)));

	internal static CultureInfo Culture { get; set; }

	internal static string Localization_MissingManifest => GetResourceString("Localization_MissingManifest");

	internal static string Localization_MissingManifest_Parent => GetResourceString("Localization_MissingManifest_Parent");

	internal static string Localization_TypeMustHaveTypeName => GetResourceString("Localization_TypeMustHaveTypeName");

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static string GetResourceString(string resourceKey, string defaultValue = null)
	{
		return ResourceManager.GetString(resourceKey, Culture);
	}

	private static string GetResourceString(string resourceKey, string[] formatterNames)
	{
		string text = GetResourceString(resourceKey);
		if (formatterNames != null)
		{
			for (int i = 0; i < formatterNames.Length; i++)
			{
				text = text.Replace("{" + formatterNames[i] + "}", "{" + i + "}");
			}
		}
		return text;
	}

	internal static string FormatLocalization_MissingManifest(object p0)
	{
		return string.Format(Culture, GetResourceString("Localization_MissingManifest"), p0);
	}

	internal static string FormatLocalization_TypeMustHaveTypeName(object p0)
	{
		return string.Format(Culture, GetResourceString("Localization_TypeMustHaveTypeName"), p0);
	}
}
