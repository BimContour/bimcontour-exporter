using System;
using System.Globalization;

namespace Volo.Abp.Localization;

internal static class CultureHelper
{
	public static bool IsRtl => CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft;

	public static IDisposable Use(string culture, string? uiCulture = null)
	{
		Check.NotNull<string>(culture, "culture");
		return Use(new CultureInfo(culture), (uiCulture == null) ? null : new CultureInfo(uiCulture));
	}

	public static IDisposable Use(CultureInfo culture, CultureInfo? uiCulture = null)
	{
		Check.NotNull(culture, "culture");
		CultureInfo currentCulture = CultureInfo.CurrentCulture;
		CultureInfo currentUICulture = CultureInfo.CurrentUICulture;
		CultureInfo.CurrentCulture = culture;
		CultureInfo.CurrentUICulture = uiCulture ?? culture;
		return new DisposeAction<(CultureInfo, CultureInfo)>(((CultureInfo, CultureInfo) state) =>
		{
			(CultureInfo, CultureInfo) tuple = state;
			CultureInfo item = tuple.Item1;
			CultureInfo item2 = tuple.Item2;
			CultureInfo.CurrentCulture = item;
			CultureInfo.CurrentUICulture = item2;
		}, (currentCulture, currentUICulture));
	}

	public static bool IsValidCultureCode(string cultureCode)
	{
		if (AbpStringExtensions.IsNullOrWhiteSpace(cultureCode))
		{
			return false;
		}
		try
		{
			CultureInfo.GetCultureInfo(cultureCode);
			return true;
		}
		catch (CultureNotFoundException)
		{
			return false;
		}
	}

	public static string GetBaseCultureName(string cultureName)
	{
		return new CultureInfo(cultureName).Parent.Name;
	}

	public static bool IsCompatibleCulture(string sourceCultureName, string targetCultureName)
	{
		if (sourceCultureName == targetCultureName)
		{
			return true;
		}
		if (sourceCultureName.StartsWith("zh") && targetCultureName.StartsWith("zh"))
		{
			CultureInfo cultureInfo = new CultureInfo(targetCultureName);
			do
			{
				if (cultureInfo.Name == sourceCultureName)
				{
					return true;
				}
				cultureInfo = new CultureInfo(cultureInfo.Name).Parent;
			}
			while (!cultureInfo.Equals(CultureInfo.InvariantCulture));
		}
		if (sourceCultureName.Contains("-"))
		{
			return false;
		}
		if (!targetCultureName.Contains("-"))
		{
			return false;
		}
		if (sourceCultureName == GetBaseCultureName(targetCultureName))
		{
			return true;
		}
		return false;
	}
}
