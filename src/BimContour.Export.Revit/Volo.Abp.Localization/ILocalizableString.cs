using Microsoft.Extensions.Localization;

namespace Volo.Abp.Localization;

internal interface ILocalizableString
{
	LocalizedString Localize(IStringLocalizerFactory stringLocalizerFactory);
}
