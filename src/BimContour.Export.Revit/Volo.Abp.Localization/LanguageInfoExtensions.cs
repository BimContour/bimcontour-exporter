using System.Collections.Generic;
using System.Linq;

namespace Volo.Abp.Localization;

internal static class LanguageInfoExtensions
{
	public static T? FindByCulture<T>(this IEnumerable<T> languages, string cultureName, string? uiCultureName = null) where T : class, ILanguageInfo
	{
		if (uiCultureName == null)
		{
			uiCultureName = cultureName;
		}
		List<T> source = languages.ToList();
		return source.FirstOrDefault((T l) => l.CultureName == cultureName && l.UiCultureName == uiCultureName) ?? source.FirstOrDefault((T l) => l.CultureName == cultureName) ?? source.FirstOrDefault((T l) => l.UiCultureName == uiCultureName);
	}
}
