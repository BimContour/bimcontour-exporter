using System;
using System.Collections.Generic;
using System.Windows.Automation.Peers;

namespace MaterialDesignThemes.Wpf.Automation.Peers;

internal class TreeListViewItemAutomationPeer : ListBoxItemAutomationPeer
{
	public TreeListViewItemAutomationPeer(object owner, SelectorAutomationPeer selectorAutomationPeer)
		: base(owner, selectorAutomationPeer)
	{
	}

	protected override List<AutomationPeer> GetChildrenCore()
	{
		List<AutomationPeer> childrenCore = base.GetChildrenCore();
		ItemsControlAutomationPeer itemsControlAutomationPeer = ItemsControlAutomationPeer;
		if (itemsControlAutomationPeer is TreeListViewAutomationPeer selectorAutomationPeer && itemsControlAutomationPeer.Owner is TreeListView treeListView && treeListView.ItemContainerGenerator.ContainerFromItem(Item) is TreeListViewItem container)
		{
			int num = treeListView.ItemContainerGenerator.IndexFromContainer(container);
			if (num >= 0)
			{
				foreach (int item in treeListView.InternalItemsSource?.GetDirectChildrenIndexes(num) ?? Array.Empty<int>())
				{
					childrenCore.Add(new TreeListViewItemAutomationPeer(treeListView.Items[item], selectorAutomationPeer));
				}
			}
		}
		return childrenCore;
	}

	public override object GetPattern(PatternInterface patternInterface)
	{
		if (patternInterface == PatternInterface.ExpandCollapse)
		{
			return this;
		}
		return base.GetPattern(patternInterface);
	}

	protected override AutomationControlType GetAutomationControlTypeCore()
	{
		return AutomationControlType.TreeItem;
	}

	protected override string GetClassNameCore()
	{
		return "TreeListViewItem";
	}
}
