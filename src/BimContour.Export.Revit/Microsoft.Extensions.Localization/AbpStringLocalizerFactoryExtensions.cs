using System.Threading.Tasks;
using Volo.Abp;

namespace Microsoft.Extensions.Localization;

internal static class AbpStringLocalizerFactoryExtensions
{
	public static IStringLocalizer? CreateDefaultOrNull(this IStringLocalizerFactory localizerFactory)
	{
		return (localizerFactory as IAbpStringLocalizerFactory)?.CreateDefaultOrNull();
	}

	public static IStringLocalizer? CreateByResourceNameOrNull(this IStringLocalizerFactory localizerFactory, string resourceName)
	{
		return (localizerFactory as IAbpStringLocalizerFactory)?.CreateByResourceNameOrNull(resourceName);
	}

	public static IStringLocalizer CreateByResourceName(this IStringLocalizerFactory localizerFactory, string resourceName)
	{
		return localizerFactory.CreateByResourceNameOrNull(resourceName) ?? throw new AbpException("Couldn't find a localizer with given resource name: " + resourceName);
	}

	public static async Task<IStringLocalizer?> CreateByResourceNameOrNullAsync(this IStringLocalizerFactory localizerFactory, string resourceName)
	{
		if (!(localizerFactory is IAbpStringLocalizerFactory abpStringLocalizerFactory))
		{
			return null;
		}
		return await abpStringLocalizerFactory.CreateByResourceNameOrNullAsync(resourceName).ConfigureAwait(continueOnCapturedContext: false);
	}

	public static async Task<IStringLocalizer> CreateByResourceNameAsync(this IStringLocalizerFactory localizerFactory, string resourceName)
	{
		return (await localizerFactory.CreateByResourceNameOrNullAsync(resourceName).ConfigureAwait(continueOnCapturedContext: false)) ?? throw new AbpException("Couldn't find a localizer with given resource name: " + resourceName);
	}
}
