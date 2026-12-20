using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace MahApps.Metro.Controls;

internal static class ItemHelper
{
	public static readonly DependencyProperty ActiveSelectionBackgroundBrushProperty = DependencyProperty.RegisterAttached("ActiveSelectionBackgroundBrush", typeof(Brush), typeof(ItemHelper), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.Inherits));

	public static readonly DependencyProperty ActiveSelectionForegroundBrushProperty = DependencyProperty.RegisterAttached("ActiveSelectionForegroundBrush", typeof(Brush), typeof(ItemHelper), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.Inherits));

	public static readonly DependencyProperty SelectedBackgroundBrushProperty = DependencyProperty.RegisterAttached("SelectedBackgroundBrush", typeof(Brush), typeof(ItemHelper), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.Inherits));

	public static readonly DependencyProperty SelectedForegroundBrushProperty = DependencyProperty.RegisterAttached("SelectedForegroundBrush", typeof(Brush), typeof(ItemHelper), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.Inherits));

	public static readonly DependencyProperty HoverBackgroundBrushProperty = DependencyProperty.RegisterAttached("HoverBackgroundBrush", typeof(Brush), typeof(ItemHelper), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.Inherits));

	public static readonly DependencyProperty HoverForegroundBrushProperty = DependencyProperty.RegisterAttached("HoverForegroundBrush", typeof(Brush), typeof(ItemHelper), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.Inherits));

	public static readonly DependencyProperty HoverSelectedBackgroundBrushProperty = DependencyProperty.RegisterAttached("HoverSelectedBackgroundBrush", typeof(Brush), typeof(ItemHelper), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.Inherits));

	public static readonly DependencyProperty HoverSelectedForegroundBrushProperty = DependencyProperty.RegisterAttached("HoverSelectedForegroundBrush", typeof(Brush), typeof(ItemHelper), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.Inherits));

	public static readonly DependencyProperty DisabledSelectedBackgroundBrushProperty = DependencyProperty.RegisterAttached("DisabledSelectedBackgroundBrush", typeof(Brush), typeof(ItemHelper), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.Inherits));

	public static readonly DependencyProperty DisabledSelectedForegroundBrushProperty = DependencyProperty.RegisterAttached("DisabledSelectedForegroundBrush", typeof(Brush), typeof(ItemHelper), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.Inherits));

	public static readonly DependencyProperty DisabledBackgroundBrushProperty = DependencyProperty.RegisterAttached("DisabledBackgroundBrush", typeof(Brush), typeof(ItemHelper), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.Inherits));

	public static readonly DependencyProperty DisabledForegroundBrushProperty = DependencyProperty.RegisterAttached("DisabledForegroundBrush", typeof(Brush), typeof(ItemHelper), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.Inherits));

	private static readonly DependencyPropertyKey IsMouseLeftButtonPressedPropertyKey = DependencyProperty.RegisterAttachedReadOnly("IsMouseLeftButtonPressed", typeof(bool), typeof(ItemHelper), new PropertyMetadata(false));

	public static readonly DependencyProperty IsMouseLeftButtonPressedProperty = IsMouseLeftButtonPressedPropertyKey.DependencyProperty;

	public static readonly DependencyProperty MouseLeftButtonPressedBackgroundBrushProperty = DependencyProperty.RegisterAttached("MouseLeftButtonPressedBackgroundBrush", typeof(Brush), typeof(ItemHelper), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender, OnMouseLeftButtonPressedBackgroundBrushPropertyChanged));

	public static readonly DependencyProperty MouseLeftButtonPressedForegroundBrushProperty = DependencyProperty.RegisterAttached("MouseLeftButtonPressedForegroundBrush", typeof(Brush), typeof(ItemHelper), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender, OnMouseLeftButtonPressedForegroundBrushPropertyChanged));

	private static readonly DependencyPropertyKey IsMouseRightButtonPressedPropertyKey = DependencyProperty.RegisterAttachedReadOnly("IsMouseRightButtonPressed", typeof(bool), typeof(ItemHelper), new PropertyMetadata(false));

	public static readonly DependencyProperty IsMouseRightButtonPressedProperty = IsMouseRightButtonPressedPropertyKey.DependencyProperty;

	public static readonly DependencyProperty MouseRightButtonPressedBackgroundBrushProperty = DependencyProperty.RegisterAttached("MouseRightButtonPressedBackgroundBrush", typeof(Brush), typeof(ItemHelper), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender, OnMouseRightButtonPressedBackgroundBrushPropertyChanged));

	public static readonly DependencyProperty MouseRightButtonPressedForegroundBrushProperty = DependencyProperty.RegisterAttached("MouseRightButtonPressedForegroundBrush", typeof(Brush), typeof(ItemHelper), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender, OnMouseRightButtonPressedForegroundBrushPropertyChanged));

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(ListBoxItem))]
	[AttachedPropertyBrowsableForType(typeof(TreeViewItem))]
	public static Brush GetActiveSelectionBackgroundBrush(UIElement element)
	{
		return (Brush)element.GetValue(ActiveSelectionBackgroundBrushProperty);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(ListBoxItem))]
	[AttachedPropertyBrowsableForType(typeof(TreeViewItem))]
	public static void SetActiveSelectionBackgroundBrush(UIElement element, Brush value)
	{
		element.SetValue(ActiveSelectionBackgroundBrushProperty, value);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(ListBoxItem))]
	[AttachedPropertyBrowsableForType(typeof(TreeViewItem))]
	public static Brush GetActiveSelectionForegroundBrush(UIElement element)
	{
		return (Brush)element.GetValue(ActiveSelectionForegroundBrushProperty);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(ListBoxItem))]
	[AttachedPropertyBrowsableForType(typeof(TreeViewItem))]
	public static void SetActiveSelectionForegroundBrush(UIElement element, Brush value)
	{
		element.SetValue(ActiveSelectionForegroundBrushProperty, value);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(ListBoxItem))]
	[AttachedPropertyBrowsableForType(typeof(TreeViewItem))]
	public static Brush GetSelectedBackgroundBrush(UIElement element)
	{
		return (Brush)element.GetValue(SelectedBackgroundBrushProperty);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(ListBoxItem))]
	[AttachedPropertyBrowsableForType(typeof(TreeViewItem))]
	public static void SetSelectedBackgroundBrush(UIElement element, Brush value)
	{
		element.SetValue(SelectedBackgroundBrushProperty, value);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(ListBoxItem))]
	[AttachedPropertyBrowsableForType(typeof(TreeViewItem))]
	public static Brush GetSelectedForegroundBrush(UIElement element)
	{
		return (Brush)element.GetValue(SelectedForegroundBrushProperty);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(ListBoxItem))]
	[AttachedPropertyBrowsableForType(typeof(TreeViewItem))]
	public static void SetSelectedForegroundBrush(UIElement element, Brush value)
	{
		element.SetValue(SelectedForegroundBrushProperty, value);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(ListBoxItem))]
	[AttachedPropertyBrowsableForType(typeof(TreeViewItem))]
	public static Brush GetHoverBackgroundBrush(UIElement element)
	{
		return (Brush)element.GetValue(HoverBackgroundBrushProperty);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(ListBoxItem))]
	[AttachedPropertyBrowsableForType(typeof(TreeViewItem))]
	public static void SetHoverBackgroundBrush(UIElement element, Brush value)
	{
		element.SetValue(HoverBackgroundBrushProperty, value);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(ListBoxItem))]
	[AttachedPropertyBrowsableForType(typeof(TreeViewItem))]
	public static Brush GetHoverForegroundBrush(UIElement element)
	{
		return (Brush)element.GetValue(HoverForegroundBrushProperty);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(ListBoxItem))]
	[AttachedPropertyBrowsableForType(typeof(TreeViewItem))]
	public static void SetHoverForegroundBrush(UIElement element, Brush value)
	{
		element.SetValue(HoverForegroundBrushProperty, value);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(ListBoxItem))]
	[AttachedPropertyBrowsableForType(typeof(TreeViewItem))]
	public static Brush GetHoverSelectedBackgroundBrush(UIElement element)
	{
		return (Brush)element.GetValue(HoverSelectedBackgroundBrushProperty);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(ListBoxItem))]
	[AttachedPropertyBrowsableForType(typeof(TreeViewItem))]
	public static void SetHoverSelectedBackgroundBrush(UIElement element, Brush value)
	{
		element.SetValue(HoverSelectedBackgroundBrushProperty, value);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(ListBoxItem))]
	[AttachedPropertyBrowsableForType(typeof(TreeViewItem))]
	public static Brush GetHoverSelectedForegroundBrush(UIElement element)
	{
		return (Brush)element.GetValue(HoverSelectedForegroundBrushProperty);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(ListBoxItem))]
	[AttachedPropertyBrowsableForType(typeof(TreeViewItem))]
	public static void SetHoverSelectedForegroundBrush(UIElement element, Brush value)
	{
		element.SetValue(HoverSelectedForegroundBrushProperty, value);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(ListBoxItem))]
	[AttachedPropertyBrowsableForType(typeof(TreeViewItem))]
	public static Brush GetDisabledSelectedBackgroundBrush(UIElement element)
	{
		return (Brush)element.GetValue(DisabledSelectedBackgroundBrushProperty);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(ListBoxItem))]
	[AttachedPropertyBrowsableForType(typeof(TreeViewItem))]
	public static void SetDisabledSelectedBackgroundBrush(UIElement element, Brush value)
	{
		element.SetValue(DisabledSelectedBackgroundBrushProperty, value);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(ListBoxItem))]
	[AttachedPropertyBrowsableForType(typeof(TreeViewItem))]
	public static Brush GetDisabledSelectedForegroundBrush(UIElement element)
	{
		return (Brush)element.GetValue(DisabledSelectedForegroundBrushProperty);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(ListBoxItem))]
	[AttachedPropertyBrowsableForType(typeof(TreeViewItem))]
	public static void SetDisabledSelectedForegroundBrush(UIElement element, Brush value)
	{
		element.SetValue(DisabledSelectedForegroundBrushProperty, value);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(ListBoxItem))]
	[AttachedPropertyBrowsableForType(typeof(TreeViewItem))]
	public static Brush GetDisabledBackgroundBrush(UIElement element)
	{
		return (Brush)element.GetValue(DisabledBackgroundBrushProperty);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(ListBoxItem))]
	[AttachedPropertyBrowsableForType(typeof(TreeViewItem))]
	public static void SetDisabledBackgroundBrush(UIElement element, Brush value)
	{
		element.SetValue(DisabledBackgroundBrushProperty, value);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(ListBoxItem))]
	[AttachedPropertyBrowsableForType(typeof(TreeViewItem))]
	public static Brush GetDisabledForegroundBrush(UIElement element)
	{
		return (Brush)element.GetValue(DisabledForegroundBrushProperty);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(ListBoxItem))]
	[AttachedPropertyBrowsableForType(typeof(TreeViewItem))]
	public static void SetDisabledForegroundBrush(UIElement element, Brush value)
	{
		element.SetValue(DisabledForegroundBrushProperty, value);
	}

	public static bool GetIsMouseLeftButtonPressed(UIElement element)
	{
		return (bool)element.GetValue(IsMouseLeftButtonPressedProperty);
	}

	private static void OnMouseLeftButtonPressedBackgroundBrushPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is UIElement uIElement && e.OldValue != e.NewValue)
		{
			uIElement.PreviewMouseLeftButtonDown -= OnPreviewMouseLeftButtonDown;
			uIElement.PreviewMouseLeftButtonUp -= OnPreviewMouseLeftButtonUp;
			uIElement.MouseEnter -= OnLeftMouseEnter;
			uIElement.MouseLeave -= OnLeftMouseLeave;
			if (e.NewValue is Brush || GetMouseLeftButtonPressedForegroundBrush(uIElement) != null)
			{
				uIElement.PreviewMouseLeftButtonDown += OnPreviewMouseLeftButtonDown;
				uIElement.PreviewMouseLeftButtonUp += OnPreviewMouseLeftButtonUp;
				uIElement.MouseEnter += OnLeftMouseEnter;
				uIElement.MouseLeave += OnLeftMouseLeave;
			}
		}
	}

	private static void OnLeftMouseEnter(object sender, MouseEventArgs e)
	{
		UIElement uIElement = (UIElement)sender;
		if (e.LeftButton == MouseButtonState.Pressed)
		{
			uIElement.SetValue(IsMouseLeftButtonPressedPropertyKey, true);
		}
	}

	private static void OnLeftMouseLeave(object sender, MouseEventArgs e)
	{
		UIElement uIElement = (UIElement)sender;
		if (e.LeftButton == MouseButtonState.Pressed && GetIsMouseLeftButtonPressed(uIElement))
		{
			uIElement.SetValue(IsMouseLeftButtonPressedPropertyKey, false);
		}
	}

	private static void OnPreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		UIElement uIElement = (UIElement)sender;
		if (e.ButtonState == MouseButtonState.Pressed)
		{
			uIElement.SetValue(IsMouseLeftButtonPressedPropertyKey, true);
		}
	}

	private static void OnPreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		UIElement uIElement = (UIElement)sender;
		if (GetIsMouseLeftButtonPressed(uIElement))
		{
			uIElement.SetValue(IsMouseLeftButtonPressedPropertyKey, false);
		}
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(ListBoxItem))]
	[AttachedPropertyBrowsableForType(typeof(TreeViewItem))]
	public static Brush GetMouseLeftButtonPressedBackgroundBrush(UIElement element)
	{
		return (Brush)element.GetValue(MouseLeftButtonPressedBackgroundBrushProperty);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(ListBoxItem))]
	[AttachedPropertyBrowsableForType(typeof(TreeViewItem))]
	public static void SetMouseLeftButtonPressedBackgroundBrush(UIElement element, Brush value)
	{
		element.SetValue(MouseLeftButtonPressedBackgroundBrushProperty, value);
	}

	private static void OnMouseLeftButtonPressedForegroundBrushPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is UIElement uIElement && e.OldValue != e.NewValue)
		{
			uIElement.PreviewMouseLeftButtonDown -= OnPreviewMouseLeftButtonDown;
			uIElement.PreviewMouseLeftButtonUp -= OnPreviewMouseLeftButtonUp;
			uIElement.MouseEnter -= OnLeftMouseEnter;
			uIElement.MouseLeave -= OnLeftMouseLeave;
			if (e.NewValue is Brush || GetMouseLeftButtonPressedBackgroundBrush(uIElement) != null)
			{
				uIElement.PreviewMouseLeftButtonDown += OnPreviewMouseLeftButtonDown;
				uIElement.PreviewMouseLeftButtonUp += OnPreviewMouseLeftButtonUp;
				uIElement.MouseEnter += OnLeftMouseEnter;
				uIElement.MouseLeave += OnLeftMouseLeave;
			}
		}
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(ListBoxItem))]
	[AttachedPropertyBrowsableForType(typeof(TreeViewItem))]
	public static Brush GetMouseLeftButtonPressedForegroundBrush(UIElement element)
	{
		return (Brush)element.GetValue(MouseLeftButtonPressedForegroundBrushProperty);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(ListBoxItem))]
	[AttachedPropertyBrowsableForType(typeof(TreeViewItem))]
	public static void SetMouseLeftButtonPressedForegroundBrush(UIElement element, Brush value)
	{
		element.SetValue(MouseLeftButtonPressedForegroundBrushProperty, value);
	}

	public static bool GetIsMouseRightButtonPressed(UIElement element)
	{
		return (bool)element.GetValue(IsMouseRightButtonPressedProperty);
	}

	private static void OnMouseRightButtonPressedBackgroundBrushPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is UIElement uIElement && e.OldValue != e.NewValue)
		{
			uIElement.PreviewMouseRightButtonDown -= OnPreviewMouseRightButtonDown;
			uIElement.PreviewMouseRightButtonUp -= OnPreviewMouseRightButtonUp;
			if (e.NewValue is Brush || GetMouseRightButtonPressedForegroundBrush(uIElement) != null)
			{
				uIElement.PreviewMouseRightButtonDown += OnPreviewMouseRightButtonDown;
				uIElement.PreviewMouseRightButtonUp += OnPreviewMouseRightButtonUp;
			}
		}
	}

	private static void OnPreviewMouseRightButtonDown(object sender, MouseButtonEventArgs e)
	{
		UIElement uIElement = (UIElement)sender;
		if (e.ButtonState == MouseButtonState.Pressed)
		{
			if (uIElement is TreeViewItem)
			{
				Mouse.Capture(uIElement, CaptureMode.SubTree);
			}
			else
			{
				Mouse.Capture(uIElement);
			}
			uIElement.SetValue(IsMouseRightButtonPressedPropertyKey, true);
		}
	}

	private static void OnPreviewMouseRightButtonUp(object sender, MouseButtonEventArgs e)
	{
		UIElement uIElement = (UIElement)sender;
		if (GetIsMouseRightButtonPressed(uIElement))
		{
			Mouse.Capture(null);
			uIElement.SetValue(IsMouseRightButtonPressedPropertyKey, false);
		}
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(ListBoxItem))]
	[AttachedPropertyBrowsableForType(typeof(TreeViewItem))]
	public static Brush GetMouseRightButtonPressedBackgroundBrush(UIElement element)
	{
		return (Brush)element.GetValue(MouseRightButtonPressedBackgroundBrushProperty);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(ListBoxItem))]
	[AttachedPropertyBrowsableForType(typeof(TreeViewItem))]
	public static void SetMouseRightButtonPressedBackgroundBrush(UIElement element, Brush value)
	{
		element.SetValue(MouseRightButtonPressedBackgroundBrushProperty, value);
	}

	private static void OnMouseRightButtonPressedForegroundBrushPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is UIElement uIElement && e.OldValue != e.NewValue)
		{
			uIElement.PreviewMouseRightButtonDown -= OnPreviewMouseRightButtonDown;
			uIElement.PreviewMouseRightButtonUp -= OnPreviewMouseRightButtonUp;
			if (e.NewValue is Brush || GetMouseRightButtonPressedBackgroundBrush(uIElement) != null)
			{
				uIElement.PreviewMouseRightButtonDown += OnPreviewMouseRightButtonDown;
				uIElement.PreviewMouseRightButtonUp += OnPreviewMouseRightButtonUp;
			}
		}
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(ListBoxItem))]
	[AttachedPropertyBrowsableForType(typeof(TreeViewItem))]
	public static Brush GetMouseRightButtonPressedForegroundBrush(UIElement element)
	{
		return (Brush)element.GetValue(MouseRightButtonPressedForegroundBrushProperty);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(ListBoxItem))]
	[AttachedPropertyBrowsableForType(typeof(TreeViewItem))]
	public static void SetMouseRightButtonPressedForegroundBrush(UIElement element, Brush value)
	{
		element.SetValue(MouseRightButtonPressedForegroundBrushProperty, value);
	}
}
