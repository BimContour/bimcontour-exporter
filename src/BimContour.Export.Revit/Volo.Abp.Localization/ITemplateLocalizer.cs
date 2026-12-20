using Microsoft.Extensions.Localization;

namespace Volo.Abp.Localization;

internal interface ITemplateLocalizer
{
	string Localize(IStringLocalizer localizer, string text);
}
