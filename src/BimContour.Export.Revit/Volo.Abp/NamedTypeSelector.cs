using System;

namespace Volo.Abp;

internal class NamedTypeSelector
{
	public string Name { get; set; }

	public Func<Type, bool> Predicate { get; set; }

	public NamedTypeSelector(string name, Func<Type, bool> predicate)
	{
		Name = name;
		Predicate = predicate;
	}
}
