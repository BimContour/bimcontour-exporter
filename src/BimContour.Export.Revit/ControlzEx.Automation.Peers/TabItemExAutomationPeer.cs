using System.Collections.Generic;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using ControlzEx.Controls;

namespace ControlzEx.Automation.Peers;

internal class TabItemExAutomationPeer : TabItemAutomationPeer
{
	public TabItemExAutomationPeer(object owner, TabControlAutomationPeer tabControlAutomationPeer)
		: base(owner, tabControlAutomationPeer)
	{
	}

	protected override List<AutomationPeer> GetChildrenCore()
	{
		List<AutomationPeer> list = base.GetChildrenCore();
		if (!(GetWrapper() is TabItem { IsSelected: not false } tabItem))
		{
			return list;
		}
		if (!(ItemsControlAutomationPeer.Owner is TabControlEx tabControlEx))
		{
			return list;
		}
		ContentPresenter contentPresenter = tabControlEx.FindChildContentPresenter(tabItem.Content, tabItem);
		if (contentPresenter != null)
		{
			FrameworkElementAutomationPeer frameworkElementAutomationPeer = new FrameworkElementAutomationPeer(contentPresenter);
			List<AutomationPeer> children = frameworkElementAutomationPeer.GetChildren();
			if (children != null)
			{
				if (list == null)
				{
					list = children;
				}
				else
				{
					list.AddRange(children);
				}
			}
		}
		return list;
	}

	private UIElement GetWrapper()
	{
		TabControlEx tabControlEx = (TabControlEx)(ItemsControlAutomationPeer?.Owner);
		if (tabControlEx == null)
		{
			return null;
		}
		if (tabControlEx.IsItemItsOwnContainer(Item))
		{
			return Item as UIElement;
		}
		return tabControlEx.ItemContainerGenerator.ContainerFromItem(Item) as UIElement;
	}
}
