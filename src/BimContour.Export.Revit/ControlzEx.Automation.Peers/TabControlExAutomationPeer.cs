using System.Windows.Automation.Peers;
using System.Windows.Controls;

namespace ControlzEx.Automation.Peers;

internal class TabControlExAutomationPeer : TabControlAutomationPeer
{
	public TabControlExAutomationPeer(TabControl owner)
		: base(owner)
	{
	}

	protected override ItemAutomationPeer CreateItemAutomationPeer(object item)
	{
		return new TabItemExAutomationPeer(item, this);
	}
}
