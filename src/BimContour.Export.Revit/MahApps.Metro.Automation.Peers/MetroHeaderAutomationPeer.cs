using System.Windows.Automation.Peers;
using System.Windows.Controls;

namespace MahApps.Metro.Automation.Peers;

internal class MetroHeaderAutomationPeer : GroupBoxAutomationPeer
{
	public MetroHeaderAutomationPeer(GroupBox owner)
		: base(owner)
	{
	}

	protected override string GetClassNameCore()
	{
		return "MetroHeader";
	}
}
