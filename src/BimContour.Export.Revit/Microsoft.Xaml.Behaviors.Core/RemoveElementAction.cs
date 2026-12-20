using System;
using System.Windows;
using System.Windows.Controls;

namespace Microsoft.Xaml.Behaviors.Core;

internal class RemoveElementAction : TargetedTriggerAction<FrameworkElement>
{
	protected override void Invoke(object parameter)
	{
		if (AssociatedObject == null || Target == null)
		{
			return;
		}
		DependencyObject parent = Target.Parent;
		if (parent is Panel panel)
		{
			panel.Children.Remove(Target);
		}
		else if (parent is ContentControl contentControl)
		{
			if (contentControl.Content == Target)
			{
				contentControl.Content = null;
			}
		}
		else if (parent is ItemsControl itemsControl)
		{
			itemsControl.Items.Remove(Target);
		}
		else if (parent is Page page)
		{
			if (page.Content == Target)
			{
				page.Content = null;
			}
		}
		else if (parent is Decorator decorator)
		{
			if (decorator.Child == Target)
			{
				decorator.Child = null;
			}
		}
		else if (parent != null)
		{
			throw new InvalidOperationException(ExceptionStringTable.UnsupportedRemoveTargetExceptionMessage);
		}
	}
}
