using System.Windows;
using System.Windows.Data;
using ControlzEx.Behaviors;
using ControlzEx.Windows.Shell;
using MahApps.Metro.Controls;

namespace MahApps.Metro.Behaviors;

internal class BorderlessWindowBehavior : WindowChromeBehavior
{
	protected override void OnAttached()
	{
		BindingOperations.SetBinding(this, WindowChromeBehavior.IgnoreTaskbarOnMaximizeProperty, new Binding
		{
			Path = new PropertyPath(MetroWindow.IgnoreTaskbarOnMaximizeProperty),
			Source = AssociatedObject
		});
		BindingOperations.SetBinding(this, WindowChromeBehavior.ResizeBorderThicknessProperty, new Binding
		{
			Path = new PropertyPath(MetroWindow.ResizeBorderThicknessProperty),
			Source = AssociatedObject
		});
		BindingOperations.SetBinding(this, WindowChromeBehavior.TryToBeFlickerFreeProperty, new Binding
		{
			Path = new PropertyPath(MetroWindow.TryToBeFlickerFreeProperty),
			Source = AssociatedObject
		});
		BindingOperations.SetBinding(this, WindowChromeBehavior.KeepBorderOnMaximizeProperty, new Binding
		{
			Path = new PropertyPath(MetroWindow.KeepBorderOnMaximizeProperty),
			Source = AssociatedObject
		});
		BindingOperations.SetBinding(this, WindowChromeBehavior.EnableMinimizeProperty, new Binding
		{
			Path = new PropertyPath(MetroWindow.ShowMinButtonProperty),
			Source = AssociatedObject
		});
		BindingOperations.SetBinding(this, WindowChromeBehavior.EnableMaxRestoreProperty, new Binding
		{
			Path = new PropertyPath(MetroWindow.ShowMaxRestoreButtonProperty),
			Source = AssociatedObject
		});
		base.OnAttached();
	}

	protected override void OnDetaching()
	{
		BindingOperations.ClearBinding(this, WindowChromeBehavior.IgnoreTaskbarOnMaximizeProperty);
		BindingOperations.ClearBinding(this, WindowChromeBehavior.ResizeBorderThicknessProperty);
		BindingOperations.ClearBinding(this, WindowChromeBehavior.TryToBeFlickerFreeProperty);
		BindingOperations.ClearBinding(this, WindowChromeBehavior.KeepBorderOnMaximizeProperty);
		BindingOperations.ClearBinding(this, WindowChromeBehavior.EnableMinimizeProperty);
		BindingOperations.ClearBinding(this, WindowChromeBehavior.EnableMaxRestoreProperty);
		base.OnDetaching();
	}

	protected override void AssociatedObject_Loaded(object sender, RoutedEventArgs e)
	{
		if (sender is MetroWindow metroWindow)
		{
			metroWindow.SetIsHitTestVisibleInChromeProperty<UIElement>("PART_Icon");
			if (metroWindow.ResizeMode != ResizeMode.NoResize)
			{
				metroWindow.SetWindowChromeResizeGripDirection("WindowResizeGrip", ResizeGripDirection.BottomRight);
			}
		}
	}
}
