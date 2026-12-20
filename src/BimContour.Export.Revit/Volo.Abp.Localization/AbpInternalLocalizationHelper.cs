using System;
using Microsoft.Extensions.Localization;

namespace Volo.Abp.Localization;

internal static class AbpInternalLocalizationHelper
{
	[Obsolete("Use IAbpEnumLocalizer instead.")]
	public static string LocalizeWithFallback(IStringLocalizer?[] localizers, string[] keys, string defaultValue)
	{
		foreach (string name in keys)
		{
			foreach (IStringLocalizer stringLocalizer in localizers)
			{
				if (stringLocalizer != null)
				{
					LocalizedString localizedString = stringLocalizer[name];
					if (!localizedString.ResourceNotFound)
					{
						return localizedString.Value;
					}
				}
			}
		}
		return defaultValue;
	}
}
