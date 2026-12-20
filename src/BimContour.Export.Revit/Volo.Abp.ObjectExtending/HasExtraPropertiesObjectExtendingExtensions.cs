using Volo.Abp.Data;

namespace Volo.Abp.ObjectExtending;

internal static class HasExtraPropertiesObjectExtendingExtensions
{
	public static void MapExtraPropertiesTo<TSource, TDestination>(this TSource source, TDestination destination, MappingPropertyDefinitionChecks? definitionChecks = null, string[]? ignoredProperties = null) where TSource : IHasExtraProperties where TDestination : IHasExtraProperties
	{
		ExtensibleObjectMapper.MapExtraPropertiesTo(source, destination, definitionChecks, ignoredProperties);
	}
}
