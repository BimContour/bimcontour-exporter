using System;
using Microsoft.Extensions.Localization;

namespace Volo.Abp.Localization;

internal static class HasNameWithLocalizableDisplayNameExtensions
{
	public static string GetLocalizedDisplayName(this IHasNameWithLocalizableDisplayName source, IStringLocalizerFactory stringLocalizerFactory, string? localizationNamePrefix = "DisplayName:")
	{
		if (source.DisplayName != null)
		{
			return source.DisplayName.Localize(stringLocalizerFactory);
		}
		IStringLocalizer stringLocalizer = stringLocalizerFactory.CreateDefaultOrNull();
		if (stringLocalizer == null)
		{
			return source.Name;
		}
		LocalizedString localizedString = stringLocalizer[localizationNamePrefix + source.Name];
		if (!localizedString.ResourceNotFound || localizationNamePrefix.IsNullOrEmpty())
		{
			return localizedString;
		}
		return stringLocalizer[source.Name];
	}
}
