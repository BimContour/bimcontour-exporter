using System.Runtime.CompilerServices;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Automation.Provider;
using MahApps.Metro.Controls;

namespace MahApps.Metro.Automation.Peers;

internal class ToggleSwitchAutomationPeer : FrameworkElementAutomationPeer, IToggleProvider
{
	public ToggleState ToggleState => ConvertToToggleState(((ToggleSwitch)Owner).IsOn);

	public ToggleSwitchAutomationPeer(ToggleSwitch owner)
		: base(owner)
	{
	}

	protected override string GetClassNameCore()
	{
		return "ToggleSwitch";
	}

	protected override AutomationControlType GetAutomationControlTypeCore()
	{
		return AutomationControlType.Button;
	}

	public override object GetPattern(PatternInterface patternInterface)
	{
		if (patternInterface != PatternInterface.Toggle)
		{
			return base.GetPattern(patternInterface);
		}
		return this;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal virtual void RaiseToggleStatePropertyChangedEvent(bool oldValue, bool newValue)
	{
		if (oldValue != newValue)
		{
			RaisePropertyChangedEvent(TogglePatternIdentifiers.ToggleStateProperty, ConvertToToggleState(oldValue), ConvertToToggleState(newValue));
		}
	}

	private static ToggleState ConvertToToggleState(bool value)
	{
		if (!value)
		{
			return ToggleState.Off;
		}
		return ToggleState.On;
	}

	public void Toggle()
	{
		if (IsEnabled())
		{
			((ToggleSwitch)Owner).AutomationPeerToggle();
		}
	}
}
