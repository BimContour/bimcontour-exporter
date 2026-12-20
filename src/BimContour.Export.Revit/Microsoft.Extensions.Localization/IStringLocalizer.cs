using System.Collections.Generic;

namespace Microsoft.Extensions.Localization;

internal interface IStringLocalizer
{
	LocalizedString this[string name] { get; }

	LocalizedString this[string name, params object[] arguments] { get; }

	IEnumerable<LocalizedString> GetAllStrings(bool includeParentCultures);
}
internal interface IStringLocalizer<out T> : IStringLocalizer
{
}
