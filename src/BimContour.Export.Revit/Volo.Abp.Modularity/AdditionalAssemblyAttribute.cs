using System;
using System.Linq;
using System.Reflection;

namespace Volo.Abp.Modularity;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
internal class AdditionalAssemblyAttribute : Attribute, IAdditionalModuleAssemblyProvider
{
	public Type[] TypesInAssemblies { get; }

	public AdditionalAssemblyAttribute(params Type[]? typesInAssemblies)
	{
		TypesInAssemblies = typesInAssemblies ?? Type.EmptyTypes;
	}

	public virtual Assembly[] GetAssemblies()
	{
		return TypesInAssemblies.Select((Type t) => t.Assembly).Distinct().ToArray();
	}
}
