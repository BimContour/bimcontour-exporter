using System;

namespace CommunityToolkit.Mvvm.ComponentModel;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
internal sealed class INotifyPropertyChangedAttribute : Attribute
{
	public bool IncludeAdditionalHelperMethods { get; set; } = true;
}
