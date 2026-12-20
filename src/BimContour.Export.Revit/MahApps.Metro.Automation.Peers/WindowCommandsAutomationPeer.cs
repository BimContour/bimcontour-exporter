using System.Windows;
using System.Windows.Automation.Peers;
using MahApps.Metro.Controls;

namespace MahApps.Metro.Automation.Peers;

internal class WindowCommandsAutomationPeer : FrameworkElementAutomationPeer
{
	public WindowCommandsAutomationPeer(WindowCommands owner)
		: base(owner)
	{
	}

	protected override string GetClassNameCore()
	{
		return "WindowCommands";
	}

	protected override AutomationControlType GetAutomationControlTypeCore()
	{
		return AutomationControlType.ToolBar;
	}

	protected override string GetNameCore()
	{
		string text = base.GetNameCore();
		if (string.IsNullOrEmpty(text))
		{
			text = ((WindowCommands)Owner).Name;
		}
		if (string.IsNullOrEmpty(text))
		{
			text = GetClassNameCore();
		}
		return text;
	}

	protected override bool IsOffscreenCore()
	{
		if (((WindowCommands)Owner).HasItems)
		{
			return base.IsOffscreenCore();
		}
		return true;
	}

	protected override Point GetClickablePointCore()
	{
		if (!((WindowCommands)Owner).HasItems)
		{
			return new Point(double.NaN, double.NaN);
		}
		return base.GetClickablePointCore();
	}
}
