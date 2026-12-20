using System.Windows.Automation.Peers;
using MahApps.Metro.Controls.Dialogs;

namespace MahApps.Metro.Automation.Peers;

internal class MetroDialogAutomationPeer : FrameworkElementAutomationPeer
{
	public MetroDialogAutomationPeer(BaseMetroDialog owner)
		: base(owner)
	{
	}

	protected override string GetClassNameCore()
	{
		return Owner.GetType().Name;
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
			text = ((BaseMetroDialog)Owner).Title;
		}
		if (string.IsNullOrEmpty(text))
		{
			text = ((BaseMetroDialog)Owner).Name;
		}
		if (string.IsNullOrEmpty(text))
		{
			text = GetClassNameCore();
		}
		return text;
	}
}
