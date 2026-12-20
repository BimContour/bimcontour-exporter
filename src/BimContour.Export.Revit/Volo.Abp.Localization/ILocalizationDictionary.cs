using System.Collections.Generic;
using Microsoft.Extensions.Localization;

namespace Volo.Abp.Localization;

internal interface ILocalizationDictionary
{
	string CultureName { get; }

	LocalizedString? GetOrNull(string name);

	void Fill(Dictionary<string, LocalizedString> dictionary);
}
