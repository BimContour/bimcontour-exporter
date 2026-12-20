using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using MahApps.Metro.ValueBoxes;

namespace MahApps.Metro.Controls;

internal static class ScrollViewerHelper
{
	public static readonly DependencyProperty VerticalScrollBarOnLeftSideProperty = DependencyProperty.RegisterAttached("VerticalScrollBarOnLeftSide", typeof(bool), typeof(ScrollViewerHelper), new FrameworkPropertyMetadata(BooleanBoxes.FalseBox, FrameworkPropertyMetadataOptions.AffectsArrange | FrameworkPropertyMetadataOptions.Inherits));

	public static readonly DependencyProperty IsHorizontalScrollWheelEnabledProperty = DependencyProperty.RegisterAttached("IsHorizontalScrollWheelEnabled", typeof(bool), typeof(ScrollViewerHelper), new PropertyMetadata(BooleanBoxes.FalseBox, OnIsHorizontalScrollWheelEnabledPropertyChangedCallback));

	public static readonly DependencyProperty EndOfVerticalScrollReachedCommandProperty = DependencyProperty.RegisterAttached("EndOfVerticalScrollReachedCommand", typeof(ICommand), typeof(ScrollViewerHelper), new FrameworkPropertyMetadata(null, EndOfVerticalScrollReachedCommandPropertyChanged));

	public static readonly DependencyProperty EndOfHorizontalScrollReachedCommandProperty = DependencyProperty.RegisterAttached("EndOfHorizontalScrollReachedCommand", typeof(ICommand), typeof(ScrollViewerHelper), new FrameworkPropertyMetadata(null, EndOfHorizontalScrollReachedCommandPropertyChanged));

	public static readonly DependencyProperty EndOfScrollReachedCommandParameterProperty = DependencyProperty.RegisterAttached("EndOfScrollReachedCommandParameter", typeof(object), typeof(ScrollViewerHelper), new FrameworkPropertyMetadata(null, EndOfScrollReachedCommandParameterPropertyChanged));

	public static readonly DependencyProperty BubbleUpScrollEventToParentScrollviewerProperty = DependencyProperty.RegisterAttached("BubbleUpScrollEventToParentScrollviewer", typeof(bool), typeof(ScrollViewerHelper), new FrameworkPropertyMetadata(false, OnBubbleUpScrollEventToParentScrollviewerPropertyChanged));

	private static readonly List<MouseWheelEventArgs> _reentrantList = new List<MouseWheelEventArgs>();

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(ScrollViewer))]
	public static bool GetVerticalScrollBarOnLeftSide(UIElement element)
	{
		return (bool)element.GetValue(VerticalScrollBarOnLeftSideProperty);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(ScrollViewer))]
	public static void SetVerticalScrollBarOnLeftSide(UIElement element, bool value)
	{
		element.SetValue(VerticalScrollBarOnLeftSideProperty, BooleanBoxes.Box(value));
	}

	private static void OnIsHorizontalScrollWheelEnabledPropertyChangedCallback(DependencyObject o, DependencyPropertyChangedEventArgs e)
	{
		if (o is ScrollViewer scrollViewer && e.NewValue != e.OldValue && e.NewValue is bool)
		{
			scrollViewer.PreviewMouseWheel -= ScrollViewerOnPreviewMouseWheel;
			if ((bool)e.NewValue)
			{
				scrollViewer.PreviewMouseWheel += ScrollViewerOnPreviewMouseWheel;
			}
		}
	}

	private static void ScrollViewerOnPreviewMouseWheel(object sender, MouseWheelEventArgs e)
	{
		if (sender is ScrollViewer { HorizontalScrollBarVisibility: not ScrollBarVisibility.Disabled } scrollViewer)
		{
			if (e.Delta > 0)
			{
				scrollViewer.LineLeft();
			}
			else
			{
				scrollViewer.LineRight();
			}
			e.Handled = true;
		}
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(UIElement))]
	public static bool GetIsHorizontalScrollWheelEnabled(UIElement element)
	{
		return (bool)element.GetValue(IsHorizontalScrollWheelEnabledProperty);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(UIElement))]
	public static void SetIsHorizontalScrollWheelEnabled(UIElement element, bool value)
	{
		element.SetValue(IsHorizontalScrollWheelEnabledProperty, BooleanBoxes.Box(value));
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(ScrollViewer))]
	[AttachedPropertyBrowsableForType(typeof(ItemsControl))]
	public static ICommand GetEndOfVerticalScrollReachedCommand(DependencyObject obj)
	{
		return (ICommand)obj.GetValue(EndOfVerticalScrollReachedCommandProperty);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(ScrollViewer))]
	[AttachedPropertyBrowsableForType(typeof(ItemsControl))]
	public static void SetEndOfVerticalScrollReachedCommand(DependencyObject obj, ICommand value)
	{
		obj.SetValue(EndOfVerticalScrollReachedCommandProperty, value);
	}

	private static void EndOfVerticalScrollReachedCommandPropertyChanged(DependencyObject obj, DependencyPropertyChangedEventArgs e)
	{
		if (e.NewValue == e.OldValue)
		{
			return;
		}
		if (obj is ItemsControl itemsControl)
		{
			if (itemsControl.IsLoaded)
			{
				itemsControl.ApplyTemplate();
				ScrollViewer scrollViewer = itemsControl.FindChild<ScrollViewer>();
				if (scrollViewer != null)
				{
					SetEndOfVerticalScrollReachedCommand(scrollViewer, e.NewValue as ICommand);
				}
			}
			else
			{
				itemsControl.Loaded -= OnEndOfVerticalScrollReachedCommandItemsControlLoaded;
				if (e.NewValue != null)
				{
					itemsControl.Loaded += OnEndOfVerticalScrollReachedCommandItemsControlLoaded;
				}
			}
		}
		else if (obj is ScrollViewer scrollViewer2)
		{
			scrollViewer2.Loaded -= OnScrollViewerLoaded;
			if (e.NewValue != null)
			{
				scrollViewer2.Loaded += OnScrollViewerLoaded;
			}
		}
	}

	private static void OnEndOfVerticalScrollReachedCommandItemsControlLoaded(object sender, RoutedEventArgs e)
	{
		if (sender is ItemsControl itemsControl)
		{
			itemsControl.ApplyTemplate();
			ScrollViewer scrollViewer = itemsControl.FindChild<ScrollViewer>();
			if (scrollViewer != null)
			{
				itemsControl.Loaded -= OnEndOfVerticalScrollReachedCommandItemsControlLoaded;
				SetEndOfVerticalScrollReachedCommand(scrollViewer, GetEndOfVerticalScrollReachedCommand(itemsControl));
			}
		}
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(ScrollViewer))]
	[AttachedPropertyBrowsableForType(typeof(ItemsControl))]
	public static ICommand GetEndOfHorizontalScrollReachedCommand(DependencyObject obj)
	{
		return (ICommand)obj.GetValue(EndOfHorizontalScrollReachedCommandProperty);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(ScrollViewer))]
	[AttachedPropertyBrowsableForType(typeof(ItemsControl))]
	public static void SetEndOfHorizontalScrollReachedCommand(DependencyObject obj, ICommand value)
	{
		obj.SetValue(EndOfHorizontalScrollReachedCommandProperty, value);
	}

	private static void EndOfHorizontalScrollReachedCommandPropertyChanged(DependencyObject obj, DependencyPropertyChangedEventArgs e)
	{
		if (e.NewValue == e.OldValue)
		{
			return;
		}
		if (obj is ItemsControl itemsControl)
		{
			if (itemsControl.IsLoaded)
			{
				itemsControl.ApplyTemplate();
				ScrollViewer scrollViewer = itemsControl.FindChild<ScrollViewer>();
				if (scrollViewer != null)
				{
					SetEndOfHorizontalScrollReachedCommand(scrollViewer, e.NewValue as ICommand);
				}
			}
			else
			{
				itemsControl.Loaded -= OnEndOfHorizontalScrollReachedCommandItemsControlLoaded;
				if (e.NewValue != null)
				{
					itemsControl.Loaded += OnEndOfHorizontalScrollReachedCommandItemsControlLoaded;
				}
			}
		}
		else if (obj is ScrollViewer scrollViewer2)
		{
			scrollViewer2.Loaded -= OnScrollViewerLoaded;
			if (e.NewValue != null)
			{
				scrollViewer2.Loaded += OnScrollViewerLoaded;
			}
		}
	}

	private static void OnEndOfHorizontalScrollReachedCommandItemsControlLoaded(object sender, RoutedEventArgs e)
	{
		if (sender is ItemsControl itemsControl)
		{
			itemsControl.ApplyTemplate();
			ScrollViewer scrollViewer = itemsControl.FindChild<ScrollViewer>();
			if (scrollViewer != null)
			{
				itemsControl.Loaded -= OnEndOfHorizontalScrollReachedCommandItemsControlLoaded;
				SetEndOfHorizontalScrollReachedCommand(scrollViewer, GetEndOfHorizontalScrollReachedCommand(itemsControl));
			}
		}
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(ScrollViewer))]
	[AttachedPropertyBrowsableForType(typeof(ItemsControl))]
	public static object GetEndOfScrollReachedCommandParameter(DependencyObject obj)
	{
		return obj.GetValue(EndOfScrollReachedCommandParameterProperty);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(ScrollViewer))]
	[AttachedPropertyBrowsableForType(typeof(ItemsControl))]
	public static void SetEndOfScrollReachedCommandParameter(DependencyObject obj, object value)
	{
		obj.SetValue(EndOfScrollReachedCommandParameterProperty, value);
	}

	private static void EndOfScrollReachedCommandParameterPropertyChanged(DependencyObject obj, DependencyPropertyChangedEventArgs e)
	{
		if (e.NewValue == e.OldValue || !(obj is ItemsControl itemsControl))
		{
			return;
		}
		if (itemsControl.IsLoaded)
		{
			itemsControl.ApplyTemplate();
			ScrollViewer scrollViewer = itemsControl.FindChild<ScrollViewer>();
			if (scrollViewer != null)
			{
				SetEndOfScrollReachedCommandParameter(scrollViewer, e.NewValue);
			}
		}
		else
		{
			itemsControl.Loaded -= OnEndOfScrollReachedCommandParameterItemsControlLoaded;
			if (e.NewValue != null)
			{
				itemsControl.Loaded += OnEndOfScrollReachedCommandParameterItemsControlLoaded;
			}
		}
	}

	private static void OnEndOfScrollReachedCommandParameterItemsControlLoaded(object sender, RoutedEventArgs e)
	{
		if (sender is ItemsControl itemsControl)
		{
			itemsControl.ApplyTemplate();
			ScrollViewer scrollViewer = itemsControl.FindChild<ScrollViewer>();
			if (scrollViewer != null)
			{
				itemsControl.Loaded -= OnEndOfScrollReachedCommandParameterItemsControlLoaded;
				SetEndOfScrollReachedCommandParameter(scrollViewer, GetEndOfScrollReachedCommandParameter(itemsControl));
			}
		}
	}

	private static void OnScrollViewerLoaded(object sender, RoutedEventArgs e)
	{
		if (sender is ScrollViewer scrollViewer)
		{
			scrollViewer.Unloaded -= OnScrollViewerUnloaded;
			scrollViewer.Unloaded += OnScrollViewerUnloaded;
			scrollViewer.ScrollChanged -= OnScrollViewerScrollChanged;
			scrollViewer.ScrollChanged += OnScrollViewerScrollChanged;
		}
	}

	private static void OnScrollViewerScrollChanged(object sender, ScrollChangedEventArgs e)
	{
		if (sender is ScrollViewer scrollViewer)
		{
			ICommand endOfVerticalScrollReachedCommand = GetEndOfVerticalScrollReachedCommand(scrollViewer);
			ICommand endOfHorizontalScrollReachedCommand = GetEndOfHorizontalScrollReachedCommand(scrollViewer);
			object parameter = GetEndOfScrollReachedCommandParameter(scrollViewer) ?? scrollViewer;
			if (endOfVerticalScrollReachedCommand != null && scrollViewer.VerticalOffset >= scrollViewer.ScrollableHeight && endOfVerticalScrollReachedCommand.CanExecute(parameter))
			{
				endOfVerticalScrollReachedCommand.Execute(parameter);
			}
			if (endOfHorizontalScrollReachedCommand != null && scrollViewer.HorizontalOffset >= scrollViewer.ScrollableWidth && endOfHorizontalScrollReachedCommand.CanExecute(parameter))
			{
				endOfHorizontalScrollReachedCommand.Execute(parameter);
			}
		}
	}

	private static void OnScrollViewerUnloaded(object sender, RoutedEventArgs e)
	{
		if (sender is ScrollViewer scrollViewer)
		{
			scrollViewer.Unloaded -= OnScrollViewerUnloaded;
			scrollViewer.ScrollChanged -= OnScrollViewerScrollChanged;
		}
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(ScrollViewer))]
	public static bool GetBubbleUpScrollEventToParentScrollviewer(DependencyObject obj)
	{
		return (bool)obj.GetValue(BubbleUpScrollEventToParentScrollviewerProperty);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(ScrollViewer))]
	public static void SetBubbleUpScrollEventToParentScrollviewer(DependencyObject obj, bool value)
	{
		obj.SetValue(BubbleUpScrollEventToParentScrollviewerProperty, value);
	}

	public static void OnBubbleUpScrollEventToParentScrollviewerPropertyChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		if (!(sender is ScrollViewer scrollViewer))
		{
			throw new ArgumentException("The dependency property can only be attached to a ScrollViewer", "sender");
		}
		if ((bool)e.NewValue)
		{
			scrollViewer.PreviewMouseWheel += HandlePreviewMouseWheel;
		}
		else if (!(bool)e.NewValue)
		{
			scrollViewer.PreviewMouseWheel -= HandlePreviewMouseWheel;
		}
	}

	private static void HandlePreviewMouseWheel(object sender, MouseWheelEventArgs e)
	{
		ScrollViewer scrollViewer = sender as ScrollViewer;
		if (!e.Handled && sender != null && !_reentrantList.Contains(e))
		{
			MouseWheelEventArgs e2 = new MouseWheelEventArgs(e.MouseDevice, e.Timestamp, e.Delta)
			{
				RoutedEvent = UIElement.PreviewMouseWheelEvent,
				Source = sender
			};
			UIElement uIElement = e.OriginalSource as UIElement;
			_reentrantList.Add(e2);
			uIElement.RaiseEvent(e2);
			_reentrantList.Remove(e2);
			if (!e2.Handled && ((e.Delta > 0 && scrollViewer.VerticalOffset == 0.0) || (e.Delta <= 0 && scrollViewer.VerticalOffset >= scrollViewer.ExtentHeight - scrollViewer.ViewportHeight)))
			{
				e.Handled = true;
				MouseWheelEventArgs e3 = new MouseWheelEventArgs(e.MouseDevice, e.Timestamp, e.Delta)
				{
					RoutedEvent = UIElement.MouseWheelEvent,
					Source = sender
				};
				UIElement uIElement2 = (UIElement)((FrameworkElement)sender).Parent;
				uIElement2.RaiseEvent(e3);
			}
		}
	}
}
