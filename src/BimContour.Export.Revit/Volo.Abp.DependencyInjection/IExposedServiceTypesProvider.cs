using System;

namespace Volo.Abp.DependencyInjection;

internal interface IExposedServiceTypesProvider
{
	Type[] GetExposedServiceTypes(Type targetType);
}
