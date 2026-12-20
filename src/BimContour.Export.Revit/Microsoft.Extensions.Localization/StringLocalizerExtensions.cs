using System.Collections.Generic;
using Microsoft.AspNetCore.Shared;

namespace Microsoft.Extensions.Localization;

internal static class StringLocalizerExtensions
{
	public static LocalizedString GetString(this IStringLocalizer stringLocalizer, string name)
	{
		_003Cdd4feb1a_002Dce47_002D44b0_002Da55e_002D354f612d07a1_003EArgumentNullThrowHelper.ThrowIfNull(stringLocalizer, "stringLocalizer");
		_003Cdd4feb1a_002Dce47_002D44b0_002Da55e_002D354f612d07a1_003EArgumentNullThrowHelper.ThrowIfNull(name, "name");
		return stringLocalizer[name];
	}

	public static LocalizedString GetString(this IStringLocalizer stringLocalizer, string name, params object[] arguments)
	{
		_003Cdd4feb1a_002Dce47_002D44b0_002Da55e_002D354f612d07a1_003EArgumentNullThrowHelper.ThrowIfNull(stringLocalizer, "stringLocalizer");
		_003Cdd4feb1a_002Dce47_002D44b0_002Da55e_002D354f612d07a1_003EArgumentNullThrowHelper.ThrowIfNull(name, "name");
		return stringLocalizer[name, arguments];
	}

	public static IEnumerable<LocalizedString> GetAllStrings(this IStringLocalizer stringLocalizer)
	{
		_003Cdd4feb1a_002Dce47_002D44b0_002Da55e_002D354f612d07a1_003EArgumentNullThrowHelper.ThrowIfNull(stringLocalizer, "stringLocalizer");
		return stringLocalizer.GetAllStrings(includeParentCultures: true);
	}
}
