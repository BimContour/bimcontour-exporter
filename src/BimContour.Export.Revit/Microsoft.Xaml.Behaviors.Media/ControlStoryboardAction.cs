using System;
using System.Windows;
using System.Windows.Media.Animation;

namespace Microsoft.Xaml.Behaviors.Media;

[CLSCompliant(false)]
internal class ControlStoryboardAction : StoryboardAction
{
	public static readonly DependencyProperty ControlStoryboardProperty = DependencyProperty.Register("ControlStoryboardOption", typeof(ControlStoryboardOption), typeof(ControlStoryboardAction));

	public ControlStoryboardOption ControlStoryboardOption
	{
		get
		{
			return (ControlStoryboardOption)GetValue(ControlStoryboardProperty);
		}
		set
		{
			SetValue(ControlStoryboardProperty, value);
		}
	}

	protected override void Invoke(object parameter)
	{
		if (AssociatedObject == null || Storyboard == null)
		{
			return;
		}
		switch (ControlStoryboardOption)
		{
		case ControlStoryboardOption.Play:
			Storyboard.Begin();
			break;
		case ControlStoryboardOption.Stop:
			Storyboard.Stop();
			break;
		case ControlStoryboardOption.TogglePlayPause:
		{
			ClockState clockState = ClockState.Stopped;
			bool flag = false;
			try
			{
				clockState = Storyboard.GetCurrentState();
				flag = Storyboard.GetIsPaused();
			}
			catch (InvalidOperationException)
			{
			}
			if (clockState == ClockState.Stopped)
			{
				Storyboard.Begin();
			}
			else if (flag)
			{
				Storyboard.Resume();
			}
			else
			{
				Storyboard.Pause();
			}
			break;
		}
		case ControlStoryboardOption.Pause:
			Storyboard.Pause();
			break;
		case ControlStoryboardOption.Resume:
			Storyboard.Resume();
			break;
		case ControlStoryboardOption.SkipToFill:
			Storyboard.SkipToFill();
			break;
		}
	}
}
