using System.Windows.Input;
using MahApps.Metro.Controls;
using MahApps.Metro.ValueBoxes;

namespace MahApps.Metro.Actions;

internal class CloseFlyoutAction : CommandTriggerAction
{
	private Flyout associatedFlyout;

	private Flyout AssociatedFlyout => associatedFlyout ?? (associatedFlyout = AssociatedObject.TryFindParent<Flyout>());

	protected override void Invoke(object parameter)
	{
		if (AssociatedObject == null || (AssociatedObject != null && !AssociatedObject.IsEnabled))
		{
			return;
		}
		ICommand command = Command;
		if (command != null)
		{
			object commandParameter = GetCommandParameter();
			if (command.CanExecute(commandParameter))
			{
				command.Execute(commandParameter);
			}
		}
		else
		{
			AssociatedFlyout?.SetCurrentValue(Flyout.IsOpenProperty, BooleanBoxes.FalseBox);
		}
	}

	protected override object GetCommandParameter()
	{
		return CommandParameter ?? AssociatedFlyout;
	}
}
