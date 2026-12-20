using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Localization;

namespace Volo.Abp.Localization;

internal class LocalizationResourceContributorList : List<ILocalizationResourceContributor>
{
	public LocalizedString? GetOrNull(string cultureName, string name, bool includeDynamicContributors = true)
	{
		foreach (ILocalizationResourceContributor item in this.Select((ILocalizationResourceContributor x) => x).Reverse())
		{
			if (includeDynamicContributors || !item.IsDynamic)
			{
				LocalizedString orNull = item.GetOrNull(cultureName, name);
				if (orNull != null)
				{
					return orNull;
				}
			}
		}
		return null;
	}

	public void Fill(string cultureName, Dictionary<string, LocalizedString> dictionary, bool includeDynamicContributors = true)
	{
		using List<ILocalizationResourceContributor>.Enumerator enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			ILocalizationResourceContributor current = enumerator.Current;
			if (includeDynamicContributors || !current.IsDynamic)
			{
				current.Fill(cultureName, dictionary);
			}
		}
	}

	public async Task FillAsync(string cultureName, Dictionary<string, LocalizedString> dictionary, bool includeDynamicContributors = true)
	{
		using Enumerator enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			ILocalizationResourceContributor current = enumerator.Current;
			if (includeDynamicContributors || !current.IsDynamic)
			{
				await current.FillAsync(cultureName, dictionary).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
	}

	internal async Task<IEnumerable<string>> GetSupportedCulturesAsync()
	{
		List<string> cultures = new List<string>();
		using Enumerator enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			ILocalizationResourceContributor current = enumerator.Current;
			List<string> list = cultures;
			list.AddRange(await current.GetSupportedCulturesAsync().ConfigureAwait(continueOnCapturedContext: false));
		}
		return cultures;
	}
}
