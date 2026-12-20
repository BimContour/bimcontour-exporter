using Volo.Abp.Localization;

namespace Volo.Abp.ExceptionHandling;

internal interface ILocalizeErrorMessage
{
	string LocalizeMessage(LocalizationContext context);
}
