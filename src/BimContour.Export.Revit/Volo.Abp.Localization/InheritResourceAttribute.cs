using System;

namespace Volo.Abp.Localization;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
internal class InheritResourceAttribute : Attribute, IInheritedResourceTypesProvider
{
	public Type[] ResourceTypes { get; }

	public InheritResourceAttribute(params Type[] resourceTypes)
	{
		ResourceTypes = resourceTypes ?? new Type[0];
	}

	public virtual Type[] GetInheritedResourceTypes()
	{
		return ResourceTypes;
	}
}
