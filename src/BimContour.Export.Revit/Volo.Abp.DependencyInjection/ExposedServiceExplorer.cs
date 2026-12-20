using System;
using System.Collections.Generic;
using System.Linq;

namespace Volo.Abp.DependencyInjection;

internal static class ExposedServiceExplorer
{
	private static readonly ExposeServicesAttribute DefaultExposeServicesAttribute = new ExposeServicesAttribute
	{
		IncludeDefaults = true,
		IncludeSelf = true
	};

	public static List<Type> GetExposedServices(Type type)
	{
		List<IExposedServiceTypesProvider> source = type.GetCustomAttributes(inherit: true).OfType<IExposedServiceTypesProvider>().ToList();
		if (source.IsNullOrEmpty() && type.GetCustomAttributes(inherit: true).OfType<IExposedKeyedServiceTypesProvider>().Any())
		{
			return Array.Empty<Type>().ToList();
		}
		return source.DefaultIfEmpty(DefaultExposeServicesAttribute).SelectMany((IExposedServiceTypesProvider p) => p.GetExposedServiceTypes(type)).Distinct()
			.ToList();
	}

	public static List<ServiceIdentifier> GetExposedKeyedServices(Type type)
	{
		return type.GetCustomAttributes(inherit: true).OfType<IExposedKeyedServiceTypesProvider>().SelectMany((IExposedKeyedServiceTypesProvider p) => p.GetExposedServiceTypes(type))
			.Distinct()
			.ToList();
	}
}
