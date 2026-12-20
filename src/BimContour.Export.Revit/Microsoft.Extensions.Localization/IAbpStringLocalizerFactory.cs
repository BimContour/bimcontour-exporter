using System.Threading.Tasks;

namespace Microsoft.Extensions.Localization;

internal interface IAbpStringLocalizerFactory
{
	IStringLocalizer? CreateDefaultOrNull();

	IStringLocalizer? CreateByResourceNameOrNull(string resourceName);

	Task<IStringLocalizer?> CreateByResourceNameOrNullAsync(string resourceName);
}
