using System;

namespace Volo.Abp.Modularity;

internal interface IDependedTypesProvider
{
	Type[] GetDependedTypes();
}
