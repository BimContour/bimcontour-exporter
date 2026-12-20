using System;
using System.Windows;
using System.Windows.Input;
using MahApps.Metro.ValueBoxes;
using Microsoft.Xaml.Behaviors;

namespace MahApps.Metro.Actions;

internal class CommandTriggerAction : TriggerAction<FrameworkElement>
{
	public static readonly DependencyProperty CommandProperty = DependencyProperty.Register("Command", typeof(ICommand), typeof(CommandTriggerAction), new PropertyMetadata(null, (DependencyObject s, DependencyPropertyChangedEventArgs e) =>
	{
		OnCommandChanged(s as CommandTriggerAction, e);
	}));

	public static readonly DependencyProperty CommandParameterProperty = DependencyProperty.Register("CommandParameter", typeof(object), typeof(CommandTriggerAction), new PropertyMetadata(null, (DependencyObject s, DependencyPropertyChangedEventArgs e) =>
	{
		CommandTriggerAction commandTriggerAction = s as CommandTriggerAction;
		if (commandTriggerAction?.AssociatedObject != null)
		{
			commandTriggerAction.EnableDisableElement();
		}
	}));

	public ICommand Command
	{
		get
		{
			return (ICommand)GetValue(CommandProperty);
		}
		set
		{
			SetValue(CommandProperty, value);
		}
	}

	public object CommandParameter
	{
		get
		{
			return GetValue(CommandParameterProperty);
		}
		set
		{
			SetValue(CommandParameterProperty, value);
		}
	}

	protected override void OnAttached()
	{
		base.OnAttached();
		EnableDisableElement();
	}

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
	}

	private static void OnCommandChanged(CommandTriggerAction action, DependencyPropertyChangedEventArgs e)
	{
		if (action != null)
		{
			if (e.OldValue != null)
			{
				((ICommand)e.OldValue).CanExecuteChanged -= action.OnCommandCanExecuteChanged;
			}
			ICommand command = (ICommand)e.NewValue;
			if (command != null)
			{
				command.CanExecuteChanged += action.OnCommandCanExecuteChanged;
			}
			action.EnableDisableElement();
		}
	}

	protected virtual object GetCommandParameter()
	{
		return CommandParameter ?? AssociatedObject;
	}

	private void EnableDisableElement()
	{
		if (AssociatedObject != null)
		{
			ICommand command = Command;
			AssociatedObject.SetCurrentValue(UIElement.IsEnabledProperty, BooleanBoxes.Box(command?.CanExecute(GetCommandParameter()) ?? true));
		}
	}

	private void OnCommandCanExecuteChanged(object sender, EventArgs e)
	{
		EnableDisableElement();
	}
}
