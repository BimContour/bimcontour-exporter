using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace MaterialDesignThemes.Wpf;

internal static class DialogHostEx
{
	public static Task<object?> ShowDialog(this Window window, object content)
	{
		return GetFirstDialogHost(window).ShowInternal(content, null, null, null);
	}

	public static Task<object?> ShowDialog(this Window window, object content, DialogOpenedEventHandler openedEventHandler)
	{
		return GetFirstDialogHost(window).ShowInternal(content, openedEventHandler, null, null);
	}

	public static Task<object?> ShowDialog(this Window window, object content, DialogClosingEventHandler closingEventHandler)
	{
		return GetFirstDialogHost(window).ShowInternal(content, null, closingEventHandler, null);
	}

	public static Task<object?> ShowDialog(this Window window, object content, DialogOpenedEventHandler openedEventHandler, DialogClosingEventHandler closingEventHandler)
	{
		return GetFirstDialogHost(window).ShowInternal(content, openedEventHandler, closingEventHandler, null);
	}

	public static Task<object?> ShowDialog(this Window window, object content, DialogOpenedEventHandler openedEventHandler, DialogClosingEventHandler closingEventHandler, DialogClosedEventHandler closedEventHandler)
	{
		return GetFirstDialogHost(window).ShowInternal(content, openedEventHandler, closingEventHandler, closedEventHandler);
	}

	public static Task<object?> ShowDialog(this DependencyObject childDependencyObject, object content)
	{
		return GetOwningDialogHost(childDependencyObject).ShowInternal(content, null, null, null);
	}

	public static Task<object?> ShowDialog(this DependencyObject childDependencyObject, object content, DialogOpenedEventHandler openedEventHandler)
	{
		return GetOwningDialogHost(childDependencyObject).ShowInternal(content, openedEventHandler, null, null);
	}

	public static Task<object?> ShowDialog(this DependencyObject childDependencyObject, object content, DialogClosingEventHandler closingEventHandler)
	{
		return GetOwningDialogHost(childDependencyObject).ShowInternal(content, null, closingEventHandler, null);
	}

	public static Task<object?> ShowDialog(this DependencyObject childDependencyObject, object content, DialogOpenedEventHandler openedEventHandler, DialogClosingEventHandler closingEventHandler)
	{
		return GetOwningDialogHost(childDependencyObject).ShowInternal(content, openedEventHandler, closingEventHandler, null);
	}

	public static Task<object?> ShowDialog(this DependencyObject childDependencyObject, object content, DialogOpenedEventHandler openedEventHandler, DialogClosingEventHandler closingEventHandler, DialogClosedEventHandler closedEventHandler)
	{
		return GetOwningDialogHost(childDependencyObject).ShowInternal(content, openedEventHandler, closingEventHandler, closedEventHandler);
	}

	private static DialogHost GetFirstDialogHost(Window window)
	{
		if (window == null)
		{
			throw new ArgumentNullException("window");
		}
		return window.VisualDepthFirstTraversal().OfType<DialogHost>().FirstOrDefault() ?? throw new InvalidOperationException("Unable to find a DialogHost in visual tree");
	}

	private static DialogHost GetOwningDialogHost(DependencyObject childDependencyObject)
	{
		if (childDependencyObject == null)
		{
			throw new ArgumentNullException("childDependencyObject");
		}
		return childDependencyObject.GetVisualAncestry().OfType<DialogHost>().FirstOrDefault() ?? throw new InvalidOperationException("Unable to find a DialogHost in visual tree ancestry");
	}
}
