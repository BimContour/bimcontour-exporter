using System;
using System.Globalization;

namespace Volo.Abp.Localization;

[Serializable]
internal class LanguageInfo : ILanguageInfo
{
	public virtual string CultureName { get; protected set; }

	public virtual string UiCultureName { get; protected set; }

	public virtual string DisplayName { get; protected set; }

	public virtual string TwoLetterISOLanguageName { get; protected set; }

	protected LanguageInfo()
	{
	}

	public LanguageInfo(string cultureName, string? uiCultureName = null, string? displayName = null)
	{
		ChangeCultureInternal(cultureName, uiCultureName, displayName);
	}

	public virtual void ChangeCulture(string cultureName, string? uiCultureName = null, string? displayName = null)
	{
		ChangeCultureInternal(cultureName, uiCultureName, displayName);
	}

	private void ChangeCultureInternal(string cultureName, string? uiCultureName, string? displayName)
	{
		CultureName = Check.NotNullOrWhiteSpace(cultureName, "cultureName");
		UiCultureName = ((!AbpStringExtensions.IsNullOrWhiteSpace(uiCultureName)) ? uiCultureName : cultureName);
		DisplayName = ((!AbpStringExtensions.IsNullOrWhiteSpace(displayName)) ? displayName : cultureName);
		TwoLetterISOLanguageName = new CultureInfo(cultureName).TwoLetterISOLanguageName;
	}
}
