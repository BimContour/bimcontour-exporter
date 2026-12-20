using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Threading;
using BimContour.Export.Domain.Services;
using BimContour.Export.Revit.Views;

namespace BimContour.Export.Revit.Services;

internal class ProgressManager : INotifyPropertyChanged, IExportProgressManager
{
	private ProgressWindow _progressWindow;

	internal EventWaitHandle ProgressWindowWaitHandle;

	public float Percent { get; set; }

	public bool IsActive { get; set; }

	public bool IsCanceled { get; set; }

	public string FileName { get; set; }

	public string Message { get; set; }

	public int Total { get; set; }

	public int Count { get; set; }

	public event PropertyChangedEventHandler PropertyChanged;

	private void ShowProgWindow()
	{
		SynchronizationContext.SetSynchronizationContext(new DispatcherSynchronizationContext(Dispatcher.CurrentDispatcher));
		_progressWindow = new ProgressWindow
		{
			DataContext = this
		};
		_progressWindow.Closing += _progressWindow_Closing;
		_progressWindow.Show();
		_progressWindow.Closed += ProgressWindowClosed;
		Dispatcher.CurrentDispatcher.BeginInvoke(new Func<bool>(ProgressWindowWaitHandle.Set));
		Dispatcher.Run();
	}

	private void _progressWindow_Closing(object sender, CancelEventArgs e)
	{
		IsCanceled = Count != Total;
	}

	private void ProgressWindowClosed(object sender, EventArgs e)
	{
		IsActive = false;
		OnPropertyChanged("IsActive");
		_progressWindow.Dispatcher?.InvokeShutdown();
	}

	public void Reset(int total, string message)
	{
		Message = message;
		Total = total;
		Percent = 0f;
		OnPropertyChanged("Percent");
		OnPropertyChanged("Total");
		OnPropertyChanged("Message");
	}

	public void Start(int total, string message, string fileName)
	{
		FileName = fileName;
		IsCanceled = false;
		OnPropertyChanged("Total");
		OnPropertyChanged("FileName");
		Reset(total, message);
		Thread thread = new Thread(ShowProgWindow);
		using (ProgressWindowWaitHandle = new AutoResetEvent(initialState: false))
		{
			IsActive = true;
			OnPropertyChanged("IsActive");
			thread.SetApartmentState(ApartmentState.STA);
			thread.IsBackground = true;
			thread.Start();
			ProgressWindowWaitHandle.WaitOne();
		}
	}

	public void Update(int count)
	{
		Count = count + 1;
		Percent = (float)count / (float)Total;
		OnPropertyChanged("Percent");
		OnPropertyChanged("Count");
	}

	protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	public void Stop()
	{
		IsActive = false;
		OnPropertyChanged("IsActive");
		if (!_progressWindow.Dispatcher.HasShutdownStarted)
		{
			_progressWindow.Dispatcher.Invoke(() =>
			{
				_progressWindow.Close();
			});
		}
		_progressWindow = null;
	}
}
