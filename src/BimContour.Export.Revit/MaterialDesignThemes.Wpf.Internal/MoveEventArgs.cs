using System;

namespace MaterialDesignThemes.Wpf.Internal;

internal class MoveEventArgs : EventArgs
{
	public int OldIndex { get; }

	public int NewIndex { get; }

	public MoveEventArgs(int oldIndex, int newIndex)
	{
		OldIndex = oldIndex;
		NewIndex = newIndex;
	}
}
