using System.Windows;
using Microsoft.Xaml.Behaviors;

namespace MahApps.Metro.Behaviors;

internal class StylizedBehaviorCollection : FreezableCollection<Behavior>
{
	protected override Freezable CreateInstanceCore()
	{
		return new StylizedBehaviorCollection();
	}
}
