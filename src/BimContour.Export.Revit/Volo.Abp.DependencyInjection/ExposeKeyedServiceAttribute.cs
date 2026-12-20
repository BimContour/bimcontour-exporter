using System;

namespace Volo.Abp.DependencyInjection;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
internal class ExposeKeyedServiceAttribute<TServiceType> : Attribute, IExposedKeyedServiceTypesProvider where TServiceType : class
{
	public ServiceIdentifier ServiceIdentifier { get; }

	public ExposeKeyedServiceAttribute(object serviceKey)
	{
		if (serviceKey == null)
		{
			throw new AbpException("serviceKey can not be null! Use ExposeServicesAttribute instead.");
		}
		ServiceIdentifier = new ServiceIdentifier(serviceKey, typeof(TServiceType));
	}

	public ServiceIdentifier[] GetExposedServiceTypes(Type targetType)
	{
		return new ServiceIdentifier[1] { ServiceIdentifier };
	}
}
