using System.Windows;
using System.Windows.Automation.Peers;

namespace MahApps.Metro.Automation.Peers;

internal class MetroWindowAutomationPeer : WindowAutomationPeer
{
	public MetroWindowAutomationPeer(Window owner)
		: base(owner)
	{
	}

	protected override string GetClassNameCore()
	{
		return "MetroWindow";
	}
}
