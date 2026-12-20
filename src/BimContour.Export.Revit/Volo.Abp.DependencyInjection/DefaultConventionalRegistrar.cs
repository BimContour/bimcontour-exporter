using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Volo.Abp.DependencyInjection;

internal class DefaultConventionalRegistrar : ConventionalRegistrarBase
{
	public override void AddType(IServiceCollection services, Type type)
	{
		if (IsConventionalRegistrationDisabled(type))
		{
			return;
		}
		DependencyAttribute dependencyAttributeOrNull = GetDependencyAttributeOrNull(type);
		ServiceLifetime? lifeTimeOrNull = GetLifeTimeOrNull(type, dependencyAttributeOrNull);
		if (!lifeTimeOrNull.HasValue)
		{
			return;
		}
		List<ServiceIdentifier> list = GetExposedKeyedServiceTypes(type).Concat(from t in GetExposedServiceTypes(type)
			select new ServiceIdentifier(t)).ToList();
		TriggerServiceExposing(services, type, list);
		foreach (ServiceIdentifier exposedServiceType in list)
		{
			List<ServiceIdentifier> allExposingServiceTypes = ((exposedServiceType.ServiceKey == null) ? list.Where((ServiceIdentifier x) => x.ServiceKey == null).ToList() : list.Where((ServiceIdentifier x) => x.ServiceKey?.ToString() == exposedServiceType.ServiceKey?.ToString()).ToList());
			ServiceDescriptor serviceDescriptor = CreateServiceDescriptor(type, exposedServiceType.ServiceKey, exposedServiceType.ServiceType, allExposingServiceTypes, lifeTimeOrNull.Value);
			if (dependencyAttributeOrNull != null && dependencyAttributeOrNull.ReplaceServices)
			{
				services.Replace(serviceDescriptor);
			}
			else if (dependencyAttributeOrNull != null && dependencyAttributeOrNull.TryRegister)
			{
				services.TryAdd(serviceDescriptor);
			}
			else
			{
				services.Add(serviceDescriptor);
			}
		}
	}
}
