using System.Threading.Tasks;

namespace Volo.Abp.Localization.External;

internal interface IExternalLocalizationStore
{
	LocalizationResourceBase? GetResourceOrNull(string resourceName);

	Task<LocalizationResourceBase?> GetResourceOrNullAsync(string resourceName);

	Task<string[]> GetResourceNamesAsync();

	Task<LocalizationResourceBase[]> GetResourcesAsync();
}
