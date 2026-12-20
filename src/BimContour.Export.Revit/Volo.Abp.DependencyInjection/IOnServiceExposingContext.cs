using System;
using System.Collections.Generic;

namespace Volo.Abp.DependencyInjection;

internal interface IOnServiceExposingContext
{
	Type ImplementationType { get; }

	List<ServiceIdentifier> ExposedTypes { get; }
}
