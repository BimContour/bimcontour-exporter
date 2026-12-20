using System.Collections.Generic;

namespace Volo.Abp.Localization;

internal abstract class LocalizationResourceBase
{
	public string ResourceName { get; }

	public List<string> BaseResourceNames { get; }

	public string? DefaultCultureName { get; set; }

	public LocalizationResourceContributorList Contributors { get; }

	public LocalizationResourceBase(string resourceName, string? defaultCultureName = null, ILocalizationResourceContributor? initialContributor = null)
	{
		ResourceName = Check.NotNullOrWhiteSpace(resourceName, "resourceName");
		DefaultCultureName = defaultCultureName;
		Contributors = new LocalizationResourceContributorList();
		BaseResourceNames = new List<string>();
		if (initialContributor != null)
		{
			Contributors.Add(initialContributor);
		}
	}
}
