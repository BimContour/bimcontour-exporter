using System.Collections.Generic;
using System.Windows.Automation.Peers;
using System.Windows.Controls;

namespace MaterialDesignThemes.Wpf.Automation.Peers;

internal class TreeListViewAutomationPeer : ListViewAutomationPeer
{
	public TreeListViewAutomationPeer(TreeListView owner)
		: base(owner)
	{
	}

	protected override AutomationControlType GetAutomationControlTypeCore()
	{
		return AutomationControlType.Tree;
	}

	protected override string GetClassNameCore()
	{
		return "TreeListView";
	}

	protected override List<AutomationPeer>? GetChildrenCore()
	{
		ItemsControl itemsControl = (ItemsControl)Owner;
		ItemCollection items = itemsControl.Items;
		List<AutomationPeer> list = null;
		if (items.Count > 0)
		{
			list = new List<AutomationPeer>(items.Count);
			for (int i = 0; i < items.Count; i++)
			{
				if (itemsControl.ItemContainerGenerator.ContainerFromIndex(i) is TreeListViewItem { Level: 0 })
				{
					list.Add(CreateItemAutomationPeer(items[i]));
				}
			}
		}
		return list;
	}

	protected override ItemAutomationPeer CreateItemAutomationPeer(object item)
	{
		return new TreeListViewItemAutomationPeer(item, this);
	}
}
