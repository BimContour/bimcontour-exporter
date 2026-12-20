using System.Windows;
using Microsoft.Xaml.Behaviors;

namespace MaterialDesignThemes.Wpf;

internal class BehaviorCollection : FreezableCollection<Behavior>
{
	protected override Freezable CreateInstanceCore()
	{
		return new BehaviorCollection();
	}
}
