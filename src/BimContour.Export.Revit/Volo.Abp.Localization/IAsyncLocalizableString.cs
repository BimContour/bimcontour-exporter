using System.Threading.Tasks;
using Microsoft.Extensions.Localization;

namespace Volo.Abp.Localization;

internal interface IAsyncLocalizableString
{
	Task<LocalizedString> LocalizeAsync(IStringLocalizerFactory stringLocalizerFactory);
}
