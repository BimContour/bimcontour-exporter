using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows.Input;

namespace CommunityToolkit.Mvvm.Input;

internal interface IAsyncRelayCommand : IRelayCommand, ICommand, INotifyPropertyChanged
{
	Task? ExecutionTask { get; }

	bool CanBeCanceled { get; }

	bool IsCancellationRequested { get; }

	bool IsRunning { get; }

	Task ExecuteAsync(object? parameter);

	void Cancel();
}
internal interface IAsyncRelayCommand<in T> : IAsyncRelayCommand, IRelayCommand, ICommand, INotifyPropertyChanged, IRelayCommand<T>
{
	Task ExecuteAsync(T? parameter);
}
