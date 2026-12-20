using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using MahApps.Metro.Controls;
using MahApps.Metro.ValueBoxes;

namespace MahApps.Metro.Behaviors;

internal static class ReloadBehavior
{
	public static readonly DependencyProperty OnDataContextChangedProperty = DependencyProperty.RegisterAttached("OnDataContextChanged", typeof(bool), typeof(ReloadBehavior), new PropertyMetadata(BooleanBoxes.FalseBox, OnOnDataContextChanged));

	public static readonly DependencyProperty OnSelectedTabChangedProperty = DependencyProperty.RegisterAttached("OnSelectedTabChanged", typeof(bool), typeof(ReloadBehavior), new PropertyMetadata(BooleanBoxes.FalseBox, OnSelectedTabChanged));

	internal static readonly DependencyProperty ContentControlProperty = DependencyProperty.RegisterAttached("ContentControl", typeof(ContentControl), typeof(ReloadBehavior), new PropertyMetadata((object)null));

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(MetroContentControl))]
	public static bool GetOnDataContextChanged(UIElement element)
	{
		return (bool)element.GetValue(OnDataContextChangedProperty);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(MetroContentControl))]
	public static void SetOnDataContextChanged(UIElement element, bool value)
	{
		element.SetValue(OnDataContextChangedProperty, BooleanBoxes.Box(value));
	}

	private static void OnOnDataContextChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
	{
		if (e.OldValue != e.NewValue && dependencyObject is MetroContentControl metroContentControl)
		{
			metroContentControl.DataContextChanged -= ReloadOnDataContextChanged;
			metroContentControl.DataContextChanged += ReloadOnDataContextChanged;
		}
	}

	private static void ReloadOnDataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		(sender as MetroContentControl)?.Reload();
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(MetroContentControl))]
	[AttachedPropertyBrowsableForType(typeof(TransitioningContentControl))]
	public static bool GetOnSelectedTabChanged(UIElement element)
	{
		return (bool)element.GetValue(OnSelectedTabChangedProperty);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(MetroContentControl))]
	[AttachedPropertyBrowsableForType(typeof(TransitioningContentControl))]
	public static void SetOnSelectedTabChanged(UIElement element, bool value)
	{
		element.SetValue(OnSelectedTabChangedProperty, BooleanBoxes.Box(value));
	}

	private static void OnSelectedTabChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
	{
		if (e.OldValue != e.NewValue)
		{
			if (dependencyObject is MetroContentControl metroContentControl)
			{
				metroContentControl.Loaded -= ReloadOnLoaded;
				metroContentControl.Loaded += ReloadOnLoaded;
			}
			else if (dependencyObject is TransitioningContentControl transitioningContentControl)
			{
				transitioningContentControl.Loaded -= ReloadOnLoaded;
				transitioningContentControl.Loaded += ReloadOnLoaded;
			}
		}
	}

	private static void ReloadOnLoaded(object sender, RoutedEventArgs e)
	{
		if (sender is ContentControl contentControl)
		{
			TabControl tabControl = contentControl.TryFindParent<TabControl>();
			if (tabControl != null)
			{
				SetContentControl(tabControl, contentControl);
				tabControl.SelectionChanged -= ReloadOnSelectionChanged;
				tabControl.SelectionChanged += ReloadOnSelectionChanged;
			}
		}
	}

	private static void ReloadOnSelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (e.OriginalSource == sender && sender is TabControl element)
		{
			ContentControl contentControl = GetContentControl(element);
			if (contentControl is MetroContentControl metroContentControl)
			{
				metroContentControl.Reload();
			}
			else if (contentControl is TransitioningContentControl transitioningContentControl)
			{
				transitioningContentControl.ReloadTransition();
			}
		}
	}

	internal static ContentControl GetContentControl(UIElement element)
	{
		return (ContentControl)element.GetValue(ContentControlProperty);
	}

	internal static void SetContentControl(UIElement element, ContentControl value)
	{
		element.SetValue(ContentControlProperty, value);
	}
}
