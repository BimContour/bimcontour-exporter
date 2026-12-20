using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using MahApps.Metro.ValueBoxes;

namespace MahApps.Metro.Controls;

internal class TransitioningContentControl : ContentControl
{
	internal const string PresentationGroup = "PresentationStates";

	internal const string HiddenState = "Hidden";

	internal const string PreviousContentPresentationSitePartName = "PreviousContentPresentationSite";

	internal const string CurrentContentPresentationSitePartName = "CurrentContentPresentationSite";

	private ContentPresenter currentContentPresentationSite;

	private ContentPresenter previousContentPresentationSite;

	private bool allowIsTransitioningPropertyWrite;

	private Storyboard currentTransition;

	public const TransitionType DefaultTransitionState = TransitionType.Default;

	public static readonly DependencyProperty IsTransitioningProperty = DependencyProperty.Register("IsTransitioning", typeof(bool), typeof(TransitioningContentControl), new PropertyMetadata(BooleanBoxes.FalseBox, OnIsTransitioningPropertyChanged));

	public static readonly DependencyProperty TransitionProperty = DependencyProperty.Register("Transition", typeof(TransitionType), typeof(TransitioningContentControl), new FrameworkPropertyMetadata(TransitionType.Default, FrameworkPropertyMetadataOptions.AffectsArrange | FrameworkPropertyMetadataOptions.Inherits, OnTransitionPropertyChanged));

	public static readonly DependencyProperty RestartTransitionOnContentChangeProperty = DependencyProperty.Register("RestartTransitionOnContentChange", typeof(bool), typeof(TransitioningContentControl), new PropertyMetadata(BooleanBoxes.FalseBox, OnRestartTransitionOnContentChangePropertyChanged));

	public static readonly DependencyProperty CustomVisualStatesProperty = DependencyProperty.Register("CustomVisualStates", typeof(ObservableCollection<VisualState>), typeof(TransitioningContentControl), new PropertyMetadata(null));

	public static readonly DependencyProperty CustomVisualStatesNameProperty = DependencyProperty.Register("CustomVisualStatesName", typeof(string), typeof(TransitioningContentControl), new PropertyMetadata("CustomTransition"));

	public ObservableCollection<VisualState> CustomVisualStates
	{
		get
		{
			return (ObservableCollection<VisualState>)GetValue(CustomVisualStatesProperty);
		}
		set
		{
			SetValue(CustomVisualStatesProperty, value);
		}
	}

	public string CustomVisualStatesName
	{
		get
		{
			return (string)GetValue(CustomVisualStatesNameProperty);
		}
		set
		{
			SetValue(CustomVisualStatesNameProperty, value);
		}
	}

	public bool IsTransitioning
	{
		get
		{
			return (bool)GetValue(IsTransitioningProperty);
		}
		private set
		{
			allowIsTransitioningPropertyWrite = true;
			SetValue(IsTransitioningProperty, BooleanBoxes.Box(value));
			allowIsTransitioningPropertyWrite = false;
		}
	}

	public TransitionType Transition
	{
		get
		{
			return (TransitionType)GetValue(TransitionProperty);
		}
		set
		{
			SetValue(TransitionProperty, value);
		}
	}

	public bool RestartTransitionOnContentChange
	{
		get
		{
			return (bool)GetValue(RestartTransitionOnContentChangeProperty);
		}
		set
		{
			SetValue(RestartTransitionOnContentChangeProperty, BooleanBoxes.Box(value));
		}
	}

	internal Storyboard CurrentTransition
	{
		get
		{
			return currentTransition;
		}
		set
		{
			if (currentTransition != null)
			{
				currentTransition.Completed -= OnTransitionCompleted;
			}
			currentTransition = value;
			if (currentTransition != null)
			{
				currentTransition.Completed += OnTransitionCompleted;
			}
		}
	}

	public event RoutedEventHandler TransitionCompleted;

	private static void OnIsTransitioningPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		TransitioningContentControl transitioningContentControl = (TransitioningContentControl)d;
		if (!transitioningContentControl.allowIsTransitioningPropertyWrite)
		{
			transitioningContentControl.IsTransitioning = (bool)e.OldValue;
			throw new InvalidOperationException();
		}
	}

	private static void OnTransitionPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		TransitioningContentControl transitioningContentControl = (TransitioningContentControl)d;
		TransitionType transitionType = (TransitionType)e.OldValue;
		TransitionType transitionType2 = (TransitionType)e.NewValue;
		if (transitioningContentControl.IsTransitioning)
		{
			transitioningContentControl.AbortTransition();
		}
		Storyboard storyboard = transitioningContentControl.GetStoryboard(transitionType2);
		if (storyboard == null)
		{
			if (VisualStates.TryGetVisualStateGroup(transitioningContentControl, "PresentationStates") != null)
			{
				transitioningContentControl.SetValue(TransitionProperty, transitionType);
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, "Temporary removed exception message", transitionType2));
			}
			transitioningContentControl.CurrentTransition = null;
		}
		else
		{
			transitioningContentControl.CurrentTransition = storyboard;
		}
	}

	private static void OnRestartTransitionOnContentChangePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		((TransitioningContentControl)d).OnRestartTransitionOnContentChangeChanged((bool)e.OldValue, (bool)e.NewValue);
	}

	protected virtual void OnRestartTransitionOnContentChangeChanged(bool oldValue, bool newValue)
	{
	}

	public TransitioningContentControl()
	{
		CustomVisualStates = new ObservableCollection<VisualState>();
		DefaultStyleKey = typeof(TransitioningContentControl);
	}

	public override void OnApplyTemplate()
	{
		if (IsTransitioning)
		{
			AbortTransition();
		}
		if (CustomVisualStates != null && CustomVisualStates.Any())
		{
			VisualStateGroup visualStateGroup = VisualStates.TryGetVisualStateGroup(this, "PresentationStates");
			if (visualStateGroup != null)
			{
				foreach (VisualState customVisualState in CustomVisualStates)
				{
					visualStateGroup.States.Add(customVisualState);
				}
			}
		}
		base.OnApplyTemplate();
		previousContentPresentationSite = GetTemplateChild("PreviousContentPresentationSite") as ContentPresenter;
		currentContentPresentationSite = GetTemplateChild("CurrentContentPresentationSite") as ContentPresenter;
		Storyboard storyboard = (CurrentTransition = GetStoryboard(Transition));
		if (storyboard == null)
		{
			TransitionType transition = Transition;
			Transition = TransitionType.Default;
			throw new MahAppsException($"'{transition}' transition could not be found!");
		}
		VisualStateManager.GoToState(this, "Hidden", useTransitions: false);
	}

	protected override void OnContentChanged(object oldContent, object newContent)
	{
		base.OnContentChanged(oldContent, newContent);
		if (oldContent != newContent)
		{
			StartTransition(oldContent, newContent);
		}
	}

	private void StartTransition(object oldContent, object newContent)
	{
		if (currentContentPresentationSite == null || previousContentPresentationSite == null)
		{
			return;
		}
		if (RestartTransitionOnContentChange)
		{
			CurrentTransition.Completed -= OnTransitionCompleted;
		}
		currentContentPresentationSite.SetCurrentValue(ContentPresenter.ContentProperty, newContent);
		previousContentPresentationSite.SetCurrentValue(ContentPresenter.ContentProperty, oldContent);
		if (!IsTransitioning || RestartTransitionOnContentChange)
		{
			if (RestartTransitionOnContentChange)
			{
				CurrentTransition.Completed += OnTransitionCompleted;
			}
			IsTransitioning = true;
			VisualStateManager.GoToState(this, "Hidden", useTransitions: false);
			VisualStateManager.GoToState(this, GetTransitionName(Transition), useTransitions: true);
		}
	}

	public void ReloadTransition()
	{
		if (currentContentPresentationSite == null || previousContentPresentationSite == null)
		{
			return;
		}
		if (RestartTransitionOnContentChange)
		{
			CurrentTransition.Completed -= OnTransitionCompleted;
		}
		if (!IsTransitioning || RestartTransitionOnContentChange)
		{
			if (RestartTransitionOnContentChange)
			{
				CurrentTransition.Completed += OnTransitionCompleted;
			}
			IsTransitioning = true;
			VisualStateManager.GoToState(this, "Hidden", useTransitions: false);
			VisualStateManager.GoToState(this, GetTransitionName(Transition), useTransitions: true);
		}
	}

	private void OnTransitionCompleted(object sender, EventArgs e)
	{
		ClockGroup clockGroup = sender as ClockGroup;
		AbortTransition();
		if (clockGroup == null || clockGroup.CurrentState == ClockState.Stopped)
		{
			TransitionCompleted?.Invoke(this, new RoutedEventArgs());
		}
	}

	public void AbortTransition()
	{
		VisualStateManager.GoToState(this, "Hidden", useTransitions: false);
		IsTransitioning = false;
		previousContentPresentationSite?.SetCurrentValue(ContentPresenter.ContentProperty, null);
	}

	private Storyboard GetStoryboard(TransitionType newTransition)
	{
		VisualStateGroup visualStateGroup = VisualStates.TryGetVisualStateGroup(this, "PresentationStates");
		Storyboard result = null;
		if (visualStateGroup != null)
		{
			string transitionName = GetTransitionName(newTransition);
			result = (from state in visualStateGroup.States.OfType<VisualState>()
				where state.Name == transitionName
				select state.Storyboard).FirstOrDefault();
		}
		return result;
	}

	private string GetTransitionName(TransitionType transition)
	{
		return transition switch
		{
			TransitionType.Normal => "Normal", 
			TransitionType.Up => "UpTransition", 
			TransitionType.Down => "DownTransition", 
			TransitionType.Right => "RightTransition", 
			TransitionType.RightReplace => "RightReplaceTransition", 
			TransitionType.Left => "LeftTransition", 
			TransitionType.LeftReplace => "LeftReplaceTransition", 
			TransitionType.Custom => CustomVisualStatesName, 
			_ => "DefaultTransition", 
		};
	}
}
