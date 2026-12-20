using Microsoft.Extensions.Localization;

namespace Volo.Abp.Localization;

internal class FixedLocalizableString : ILocalizableString
{
	public string Value { get; }

	public FixedLocalizableString(string value)
	{
		Check.NotNull<string>(value, "value");
		Value = value;
	}

	public LocalizedString Localize(IStringLocalizerFactory stringLocalizerFactory)
	{
		return new LocalizedString(Value, Value);
	}
}
