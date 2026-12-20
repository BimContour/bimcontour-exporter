using System;
using System.Windows.Threading;

namespace MaterialDesignThemes.Wpf;

internal class DialogSession
{
	private readonly DialogHost _owner;

	public bool IsEnded { get; internal set; }

	internal object? CloseParameter { get; set; }

	public object? Content => _owner.DialogContent;

	internal DialogSession(DialogHost owner)
	{
		_owner = owner ?? throw new ArgumentNullException("owner");
	}

	public void UpdateContent(object? content)
	{
		_owner.AssertTargetableContent();
		_owner.DialogContent = content;
		_owner.Dispatcher.BeginInvoke(DispatcherPriority.Background, (Action)(() =>
		{
			_owner.FocusPopup();
		}));
	}

	public void Close()
	{
		if (IsEnded)
		{
			throw new InvalidOperationException("Dialog session has ended.");
		}
		_owner.InternalClose(null);
	}

	public void Close(object? parameter)
	{
		if (IsEnded)
		{
			throw new InvalidOperationException("Dialog session has ended.");
		}
		_owner.InternalClose(parameter);
	}
}
