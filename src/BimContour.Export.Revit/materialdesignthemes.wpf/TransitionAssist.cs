using System.Windows;

namespace MaterialDesignThemes.Wpf;

internal static class TransitionAssist
{
	public static readonly DependencyProperty DisableTransitionsProperty = DependencyProperty.RegisterAttached("DisableTransitions", typeof(bool), typeof(TransitionAssist), new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.Inherits));

	public static void SetDisableTransitions(DependencyObject element, bool value)
	{
		element.SetValue(DisableTransitionsProperty, value);
	}

	public static bool GetDisableTransitions(DependencyObject element)
	{
		return (bool)element.GetValue(DisableTransitionsProperty);
	}
}
