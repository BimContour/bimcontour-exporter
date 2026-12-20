using System;

namespace Volo.Abp.Modularity;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
internal class DependsOnAttribute : Attribute, IDependedTypesProvider
{
	public Type[] DependedTypes { get; }

	public DependsOnAttribute(params Type[]? dependedTypes)
	{
		DependedTypes = dependedTypes ?? Type.EmptyTypes;
	}

	public virtual Type[] GetDependedTypes()
	{
		return DependedTypes;
	}
}
