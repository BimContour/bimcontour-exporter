namespace Microsoft.Extensions.Localization;

internal static class AbpCoreStringLocalizerFactoryExtensions
{
	public static IStringLocalizer Create<TResource>(this IStringLocalizerFactory localizerFactory)
	{
		return localizerFactory.Create(typeof(TResource));
	}
}
