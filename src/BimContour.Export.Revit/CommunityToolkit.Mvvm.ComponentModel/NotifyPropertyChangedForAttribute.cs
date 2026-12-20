using System;
using System.Linq;

namespace CommunityToolkit.Mvvm.ComponentModel;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = true, Inherited = false)]
internal sealed class NotifyPropertyChangedForAttribute : Attribute
{
	public string[] PropertyNames { get; }

	public NotifyPropertyChangedForAttribute(string propertyName)
	{
		PropertyNames = new string[1] { propertyName };
	}

	public NotifyPropertyChangedForAttribute(string propertyName, params string[] otherPropertyNames)
	{
		PropertyNames = new string[1] { propertyName }.Concat(otherPropertyNames).ToArray();
	}
}
