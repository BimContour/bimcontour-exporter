using System.Windows;

namespace Microsoft.Xaml.Behaviors;

internal interface IAttachedObject
{
	DependencyObject AssociatedObject { get; }

	void Attach(DependencyObject dependencyObject);

	void Detach();
}
