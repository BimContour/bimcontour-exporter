using System;
using System.ComponentModel;
using System.Windows;
using ControlzEx.Standard;

namespace ControlzEx.Windows.Shell;

internal static class WindowChrome
{
	public static readonly DependencyProperty IsHitTestVisibleInChromeProperty = DependencyProperty.RegisterAttached("IsHitTestVisibleInChrome", typeof(bool), typeof(WindowChrome), new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.Inherits));

	public static readonly DependencyProperty ResizeGripDirectionProperty = DependencyProperty.RegisterAttached("ResizeGripDirection", typeof(ResizeGripDirection), typeof(WindowChrome), new FrameworkPropertyMetadata(ResizeGripDirection.None, FrameworkPropertyMetadataOptions.Inherits));

	[Category("ControlzEx")]
	public static bool GetIsHitTestVisibleInChrome(IInputElement inputElement)
	{
		Verify.IsNotNull(inputElement, "inputElement");
		if (!(inputElement is DependencyObject dependencyObject))
		{
			throw new ArgumentException("The element must be a DependencyObject", "inputElement");
		}
		return (bool)dependencyObject.GetValue(IsHitTestVisibleInChromeProperty);
	}

	public static void SetIsHitTestVisibleInChrome(IInputElement inputElement, bool hitTestVisible)
	{
		Verify.IsNotNull(inputElement, "inputElement");
		if (!(inputElement is DependencyObject dependencyObject))
		{
			throw new ArgumentException("The element must be a DependencyObject", "inputElement");
		}
		dependencyObject.SetValue(IsHitTestVisibleInChromeProperty, hitTestVisible);
	}

	[Category("ControlzEx")]
	public static ResizeGripDirection GetResizeGripDirection(IInputElement inputElement)
	{
		Verify.IsNotNull(inputElement, "inputElement");
		if (!(inputElement is DependencyObject dependencyObject))
		{
			throw new ArgumentException("The element must be a DependencyObject", "inputElement");
		}
		return (ResizeGripDirection)dependencyObject.GetValue(ResizeGripDirectionProperty);
	}

	public static void SetResizeGripDirection(IInputElement inputElement, ResizeGripDirection direction)
	{
		Verify.IsNotNull(inputElement, "inputElement");
		if (!(inputElement is DependencyObject dependencyObject))
		{
			throw new ArgumentException("The element must be a DependencyObject", "inputElement");
		}
		dependencyObject.SetValue(ResizeGripDirectionProperty, direction);
	}
}
