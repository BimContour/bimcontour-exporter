using System;

namespace MaterialDesignThemes.Wpf;

internal interface IHintProxy : IDisposable
{
	bool IsLoaded { get; }

	bool IsVisible { get; }

	event EventHandler? ContentChanged;

	event EventHandler? IsVisibleChanged;

	event EventHandler? Loaded;

	event EventHandler? FocusedChanged;

	bool IsEmpty();

	bool IsFocused();
}
