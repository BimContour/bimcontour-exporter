using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;

namespace MaterialDesignThemes.Wpf.Transitions;

[MarkupExtensionReturnType(typeof(TimeSpan))]
internal class IndexedItemOffsetMultiplierExtension : MarkupExtension
{
	[ConstructorArgument("unit")]
	public TimeSpan Unit { get; set; }

	public IndexedItemOffsetMultiplierExtension(TimeSpan unit)
	{
		Unit = unit;
	}

	public override object ProvideValue(IServiceProvider serviceProvider)
	{
		if (!(serviceProvider.GetService(typeof(IProvideValueTarget)) is IProvideValueTarget provideValueTarget))
		{
			return TimeSpan.Zero;
		}
		if (provideValueTarget.TargetObject != null && provideValueTarget.TargetObject.GetType().FullName == "System.Windows.SharedDp")
		{
			return this;
		}
		if (!(provideValueTarget?.TargetObject is DependencyObject dependencyObject))
		{
			return TimeSpan.Zero;
		}
		ItemsControl itemsControl = ItemsControl.ItemsControlFromItemContainer(dependencyObject);
		if (itemsControl == null)
		{
			DependencyObject dependencyObject2 = dependencyObject;
			while (dependencyObject2 != null && itemsControl == null)
			{
				dependencyObject2 = VisualTreeHelper.GetParent(dependencyObject2);
				itemsControl = ItemsControl.ItemsControlFromItemContainer(dependencyObject2);
			}
		}
		if (itemsControl == null)
		{
			return TimeSpan.Zero;
		}
		DependencyObject dependencyObject3 = (itemsControl.IsItemItsOwnContainer(dependencyObject) ? dependencyObject : itemsControl.ItemContainerGenerator.ContainerFromItem(dependencyObject));
		if (dependencyObject3 == null)
		{
			object obj = (dependencyObject as FrameworkElement)?.DataContext;
			if (obj != null)
			{
				dependencyObject3 = itemsControl.ItemContainerGenerator.ContainerFromItem(obj);
			}
		}
		if (dependencyObject3 == null)
		{
			return TimeSpan.Zero;
		}
		int num = itemsControl.ItemContainerGenerator.IndexFromContainer(dependencyObject3);
		if (num == -1)
		{
			num = itemsControl.Items.IndexOf(dependencyObject);
		}
		if (num == -1 && dependencyObject is FrameworkElement frameworkElement)
		{
			num = itemsControl.Items.IndexOf(frameworkElement.DataContext);
		}
		return (num > -1) ? new TimeSpan(Unit.Ticks * num) : TimeSpan.Zero;
	}
}
