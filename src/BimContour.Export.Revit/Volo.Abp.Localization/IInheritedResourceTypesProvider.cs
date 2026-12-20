using System;

namespace Volo.Abp.Localization;

internal interface IInheritedResourceTypesProvider
{
	Type[] GetInheritedResourceTypes();
}
