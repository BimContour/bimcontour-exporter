using System;
using System.Collections.Generic;
using System.Reflection;
using System.Threading.Tasks;
using Microsoft.Extensions.Localization;
using Volo.Abp.DynamicProxy;
using Volo.Abp.Reflection;

namespace Volo.Abp.Localization;

internal static class AbpStringLocalizerExtensions
{
	public static IStringLocalizer GetInternalLocalizer(this IStringLocalizer stringLocalizer)
	{
		Check.NotNull(stringLocalizer, "stringLocalizer");
		Type type = stringLocalizer.GetType();
		if (!Volo.Abp.Reflection.ReflectionHelper.IsAssignableToGenericType(type, typeof(StringLocalizer<>)))
		{
			return stringLocalizer;
		}
		FieldInfo field = type.GetField("_localizer", BindingFlags.Instance | BindingFlags.NonPublic);
		if (field == null)
		{
			throw new AbpException("Could not find the _localizer field inside the " + typeof(StringLocalizer<>).FullName + " class. Probably its name has changed. Please report this issue to the ABP framework.");
		}
		return field.GetValue(stringLocalizer) as IStringLocalizer;
	}

	public static IEnumerable<LocalizedString> GetAllStrings(this IStringLocalizer stringLocalizer, bool includeParentCultures, bool includeBaseLocalizers, bool includeDynamicContributors)
	{
		if (((IStringLocalizer)ProxyHelper.UnProxy(stringLocalizer)).GetInternalLocalizer() is IAbpStringLocalizer abpStringLocalizer)
		{
			return abpStringLocalizer.GetAllStrings(includeParentCultures, includeBaseLocalizers, includeDynamicContributors);
		}
		return stringLocalizer.GetAllStrings(includeParentCultures);
	}

	public static async Task<IEnumerable<LocalizedString>> GetAllStringsAsync(this IStringLocalizer stringLocalizer, bool includeParentCultures, bool includeBaseLocalizers, bool includeDynamicContributors)
	{
		if (((IStringLocalizer)ProxyHelper.UnProxy(stringLocalizer)).GetInternalLocalizer() is IAbpStringLocalizer abpStringLocalizer)
		{
			return await abpStringLocalizer.GetAllStringsAsync(includeParentCultures, includeBaseLocalizers, includeDynamicContributors).ConfigureAwait(continueOnCapturedContext: false);
		}
		return stringLocalizer.GetAllStrings(includeParentCultures);
	}

	public static async Task<IEnumerable<string>> GetSupportedCulturesAsync(this IStringLocalizer localizer)
	{
		if (((IStringLocalizer)ProxyHelper.UnProxy(localizer)).GetInternalLocalizer() is IAbpStringLocalizer abpStringLocalizer)
		{
			return await abpStringLocalizer.GetSupportedCulturesAsync().ConfigureAwait(continueOnCapturedContext: false);
		}
		return Array.Empty<string>();
	}

	public static Task<IEnumerable<LocalizedString>> GetAllStringsAsync(this IStringLocalizer localizer)
	{
		return localizer.GetAllStringsAsync(includeParentCultures: true);
	}

	public static Task<IEnumerable<LocalizedString>> GetAllStringsAsync(this IStringLocalizer localizer, bool includeParentCultures)
	{
		Check.NotNull(localizer, "localizer");
		if (((IStringLocalizer)ProxyHelper.UnProxy(localizer)).GetInternalLocalizer() is IAbpStringLocalizer abpStringLocalizer)
		{
			return abpStringLocalizer.GetAllStringsAsync(includeParentCultures);
		}
		return Task.FromResult(localizer.GetAllStrings(includeParentCultures: true));
	}
}
