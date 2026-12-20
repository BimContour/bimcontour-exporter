using System.Windows.Automation.Peers;
using MahApps.Metro.Controls;

namespace MahApps.Metro.Automation.Peers;

internal class FlyoutAutomationPeer : FrameworkElementAutomationPeer
{
	public FlyoutAutomationPeer(Flyout owner)
		: base(owner)
	{
	}

	protected override string GetClassNameCore()
	{
		return "Flyout";
	}

	protected override AutomationControlType GetAutomationControlTypeCore()
	{
		return AutomationControlType.Custom;
	}

	protected override string GetNameCore()
	{
		string text = base.GetNameCore();
		if (string.IsNullOrEmpty(text))
		{
			text = ((Flyout)Owner).Header as string;
		}
		if (string.IsNullOrEmpty(text))
		{
			text = ((Flyout)Owner).Name;
		}
		if (string.IsNullOrEmpty(text))
		{
			text = GetClassNameCore();
		}
		return text;
	}
}
