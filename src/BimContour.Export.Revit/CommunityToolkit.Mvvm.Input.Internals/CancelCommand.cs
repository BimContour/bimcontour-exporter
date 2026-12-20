using System;
using System.ComponentModel;
using System.Windows.Input;

namespace CommunityToolkit.Mvvm.Input.Internals;

internal sealed class CancelCommand : ICommand
{
	private readonly IAsyncRelayCommand command;

	public event EventHandler? CanExecuteChanged;

	public CancelCommand(IAsyncRelayCommand command)
	{
		this.command = command;
		this.command.PropertyChanged += OnPropertyChanged;
	}

	public bool CanExecute(object? parameter)
	{
		return command.CanBeCanceled;
	}

	public void Execute(object? parameter)
	{
		command.Cancel();
	}

	private void OnPropertyChanged(object? sender, PropertyChangedEventArgs e)
	{
		string propertyName = e.PropertyName;
		if ((propertyName == null || propertyName == "CanBeCanceled") ? true : false)
		{
			CanExecuteChanged?.Invoke(this, EventArgs.Empty);
		}
	}
}
