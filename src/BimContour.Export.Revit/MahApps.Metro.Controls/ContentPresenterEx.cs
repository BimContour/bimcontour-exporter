using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using ControlzEx.Windows.Shell;

namespace MahApps.Metro.Controls;

internal class ContentPresenterEx : ContentPresenter
{
	static ContentPresenterEx()
	{
		ContentPresenter.ContentProperty.OverrideMetadata(typeof(ContentPresenterEx), new FrameworkPropertyMetadata(OnContentPropertyChanged));
	}

	private static void OnContentPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (e.OldValue is IInputElement && e.OldValue is DependencyObject target)
		{
			BindingOperations.ClearBinding(target, WindowChrome.IsHitTestVisibleInChromeProperty);
		}
		if (e.NewValue is IInputElement && e.NewValue is DependencyObject target2)
		{
			BindingOperations.SetBinding(target2, WindowChrome.IsHitTestVisibleInChromeProperty, new Binding
			{
				Path = new PropertyPath(WindowChrome.IsHitTestVisibleInChromeProperty),
				Source = d
			});
		}
	}
}
