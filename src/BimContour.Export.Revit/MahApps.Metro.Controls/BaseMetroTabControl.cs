using System;
using System.Collections;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using ControlzEx.Controls;

namespace MahApps.Metro.Controls;

internal abstract class BaseMetroTabControl : TabControlEx
{
	public delegate void TabItemClosingEventHandler(object sender, TabItemClosingEventArgs e);

	public class TabItemClosingEventArgs : CancelEventArgs
	{
		public MetroTabItem ClosingTabItem { get; private set; }

		internal TabItemClosingEventArgs(MetroTabItem item)
		{
			ClosingTabItem = item;
		}
	}

	public static readonly DependencyProperty TabStripMarginProperty;

	public static readonly DependencyProperty CloseTabCommandProperty;

	public Thickness TabStripMargin
	{
		get
		{
			return (Thickness)GetValue(TabStripMarginProperty);
		}
		set
		{
			SetValue(TabStripMarginProperty, value);
		}
	}

	public ICommand CloseTabCommand
	{
		get
		{
			return (ICommand)GetValue(CloseTabCommandProperty);
		}
		set
		{
			SetValue(CloseTabCommandProperty, value);
		}
	}

	public event TabItemClosingEventHandler TabItemClosingEvent;

	static BaseMetroTabControl()
	{
		TabStripMarginProperty = DependencyProperty.Register("TabStripMargin", typeof(Thickness), typeof(BaseMetroTabControl), new PropertyMetadata(new Thickness(0.0)));
		CloseTabCommandProperty = DependencyProperty.Register("CloseTabCommand", typeof(ICommand), typeof(BaseMetroTabControl), new PropertyMetadata(null));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(BaseMetroTabControl), new FrameworkPropertyMetadata(typeof(BaseMetroTabControl)));
	}

	protected override bool IsItemItsOwnContainerOverride(object item)
	{
		return item is TabItem;
	}

	protected override DependencyObject GetContainerForItemOverride()
	{
		return new MetroTabItem();
	}

	protected override void PrepareContainerForItemOverride(DependencyObject element, object item)
	{
		if (element != item)
		{
			element.SetValue(FrameworkElement.DataContextProperty, item);
		}
		base.PrepareContainerForItemOverride(element, item);
	}

	internal bool RaiseTabItemClosingEvent(MetroTabItem closingItem)
	{
		TabItemClosingEventHandler tabItemClosingEventHandler = TabItemClosingEvent;
		if (tabItemClosingEventHandler != null)
		{
			foreach (TabItemClosingEventHandler item in tabItemClosingEventHandler.GetInvocationList().OfType<TabItemClosingEventHandler>())
			{
				TabItemClosingEventArgs e = new TabItemClosingEventArgs(closingItem);
				item(this, e);
				if (e.Cancel)
				{
					return true;
				}
			}
		}
		return false;
	}

	internal void CloseThisTabItem(MetroTabItem tabItem)
	{
		if (tabItem == null)
		{
			throw new ArgumentNullException("tabItem");
		}
		if (CloseTabCommand != null)
		{
			object parameter = tabItem.CloseTabCommandParameter ?? tabItem;
			if (CloseTabCommand.CanExecute(parameter))
			{
				CloseTabCommand.Execute(parameter);
			}
		}
		else
		{
			if (RaiseTabItemClosingEvent(tabItem))
			{
				return;
			}
			if (ItemsSource == null)
			{
				tabItem.ClearStyle();
				Items.Remove(tabItem);
			}
			else if (ItemsSource is IList list)
			{
				object obj = list.OfType<object>().FirstOrDefault((object item) => tabItem == item || tabItem.DataContext == item);
				if (obj != null)
				{
					tabItem.ClearStyle();
					list.Remove(obj);
				}
			}
		}
	}
}
