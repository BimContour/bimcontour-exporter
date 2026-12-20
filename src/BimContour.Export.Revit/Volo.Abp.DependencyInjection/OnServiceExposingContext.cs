using System;
using System.Collections.Generic;

namespace Volo.Abp.DependencyInjection;

internal class OnServiceExposingContext : IOnServiceExposingContext
{
	public Type ImplementationType { get; }

	public List<ServiceIdentifier> ExposedTypes { get; }

	public OnServiceExposingContext(Type implementationType, List<Type> exposedTypes)
	{
		ImplementationType = Check.NotNull(implementationType, "implementationType");
		ExposedTypes = Check.NotNull(exposedTypes, "exposedTypes").ConvertAll((Type t) => new ServiceIdentifier(t));
	}

	public OnServiceExposingContext(Type implementationType, List<ServiceIdentifier> exposedTypes)
	{
		ImplementationType = Check.NotNull(implementationType, "implementationType");
		ExposedTypes = Check.NotNull(exposedTypes, "exposedTypes");
	}
}
