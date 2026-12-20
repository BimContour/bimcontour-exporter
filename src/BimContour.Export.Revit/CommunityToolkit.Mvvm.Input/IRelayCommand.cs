using System.Windows.Input;

namespace CommunityToolkit.Mvvm.Input;

public interface IRelayCommand : ICommand
{
	void NotifyCanExecuteChanged();
}
public interface IRelayCommand<in T> : IRelayCommand, ICommand
{
	bool CanExecute(T? parameter);

	void Execute(T? parameter);
}
