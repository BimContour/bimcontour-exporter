using System;

namespace Volo.Abp.DependencyInjection;

internal interface IExposedKeyedServiceTypesProvider
{
	ServiceIdentifier[] GetExposedServiceTypes(Type targetType);
}
