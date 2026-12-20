using System;
using System.Collections;
using System.Linq;
using System.Windows.Controls;
using System.Windows.Input;
using MahApps.Metro.Controls;

namespace MahApps.Metro.Actions;

internal class CloseTabItemAction : CommandTriggerAction
{
	private TabItem associatedTabItem;

	private TabItem AssociatedTabItem => associatedTabItem ?? (associatedTabItem = AssociatedObject.TryFindParent<TabItem>());

	protected override void Invoke(object parameter)
	{
		if (AssociatedObject == null || (AssociatedObject != null && !AssociatedObject.IsEnabled))
		{
			return;
		}
		TabControl tabControl = AssociatedObject.TryFindParent<TabControl>();
		TabItem tabItem = AssociatedTabItem;
		if (tabControl == null || tabItem == null)
		{
			return;
		}
		ICommand command = Command;
		if (command != null)
		{
			object commandParameter = GetCommandParameter();
			if (command.CanExecute(commandParameter))
			{
				command.Execute(commandParameter);
			}
		}
		if (tabControl is BaseMetroTabControl && tabItem is MetroTabItem)
		{
			tabControl.BeginInvoke(() =>
			{
				((BaseMetroTabControl)tabControl).CloseThisTabItem((MetroTabItem)tabItem);
			});
			return;
		}
		Action invokeAction = () =>
		{
			if (tabControl.ItemsSource == null)
			{
				tabItem.ClearStyle();
				tabControl.Items.Remove(tabItem);
			}
			else if (tabControl.ItemsSource is IList list)
			{
				object obj = list.OfType<object>().FirstOrDefault((object item) => tabItem == item || tabItem.DataContext == item);
				if (obj != null)
				{
					tabItem.ClearStyle();
					list.Remove(obj);
				}
			}
		};
		this.BeginInvoke(invokeAction);
	}

	protected override object GetCommandParameter()
	{
		return CommandParameter ?? AssociatedTabItem;
	}
}
