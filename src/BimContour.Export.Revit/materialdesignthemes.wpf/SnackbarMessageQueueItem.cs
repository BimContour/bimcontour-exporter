using System;
using System.Collections.Generic;

namespace MaterialDesignThemes.Wpf;

internal class SnackbarMessageQueueItem
{
	public object Content { get; }

	public TimeSpan Duration { get; }

	public object? ActionContent { get; }

	public Action<object?>? ActionHandler { get; }

	public object? ActionArgument { get; }

	public bool IsPromoted { get; }

	public bool AlwaysShow { get; }

	public SnackbarMessageQueueItem(object content, TimeSpan duration, object? actionContent = null, Action<object?>? actionHandler = null, object? actionArgument = null, bool isPromoted = false, bool alwaysShow = false)
	{
		Content = content;
		Duration = duration;
		ActionContent = actionContent;
		ActionHandler = actionHandler;
		ActionArgument = actionArgument;
		IsPromoted = isPromoted;
		AlwaysShow = alwaysShow;
	}

	public override bool Equals(object? obj)
	{
		if (!(obj is SnackbarMessageQueueItem snackbarMessageQueueItem))
		{
			return false;
		}
		if (EqualityComparer<object>.Default.Equals(Content, snackbarMessageQueueItem.Content))
		{
			return EqualityComparer<object>.Default.Equals(ActionContent, snackbarMessageQueueItem.ActionContent);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return (Content.GetHashCode() * 397) ^ (ActionContent?.GetHashCode() ?? 0);
	}

	public bool IsDuplicate(SnackbarMessageQueueItem value)
	{
		if (value == null)
		{
			throw new ArgumentNullException("value");
		}
		if (AlwaysShow)
		{
			return false;
		}
		return Equals(value);
	}
}
