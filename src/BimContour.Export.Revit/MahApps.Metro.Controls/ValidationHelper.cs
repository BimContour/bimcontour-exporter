using System.ComponentModel;
using System.Windows;
using MahApps.Metro.ValueBoxes;

namespace MahApps.Metro.Controls;

internal static class ValidationHelper
{
	public static readonly DependencyProperty CloseOnMouseLeftButtonDownProperty = DependencyProperty.RegisterAttached("CloseOnMouseLeftButtonDown", typeof(bool), typeof(ValidationHelper), new PropertyMetadata(BooleanBoxes.FalseBox));

	public static readonly DependencyProperty ShowValidationErrorOnMouseOverProperty = DependencyProperty.RegisterAttached("ShowValidationErrorOnMouseOver", typeof(bool), typeof(ValidationHelper), new PropertyMetadata(BooleanBoxes.FalseBox));

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(UIElement))]
	public static bool GetCloseOnMouseLeftButtonDown(UIElement element)
	{
		return (bool)element.GetValue(CloseOnMouseLeftButtonDownProperty);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(UIElement))]
	public static void SetCloseOnMouseLeftButtonDown(UIElement element, bool value)
	{
		element.SetValue(CloseOnMouseLeftButtonDownProperty, BooleanBoxes.Box(value));
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(UIElement))]
	public static bool GetShowValidationErrorOnMouseOver(UIElement element)
	{
		return (bool)element.GetValue(ShowValidationErrorOnMouseOverProperty);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(UIElement))]
	public static void SetShowValidationErrorOnMouseOver(UIElement element, bool value)
	{
		element.SetValue(ShowValidationErrorOnMouseOverProperty, BooleanBoxes.Box(value));
	}
}
