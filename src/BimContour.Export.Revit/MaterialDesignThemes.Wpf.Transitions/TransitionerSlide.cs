using System.Windows;

namespace MaterialDesignThemes.Wpf.Transitions;

internal class TransitionerSlide : TransitioningContentBase
{
	public static readonly DependencyProperty TransitionOriginProperty;

	public static readonly RoutedEvent InTransitionFinished;

	public static readonly DependencyProperty StateProperty;

	public static readonly DependencyProperty ForwardWipeProperty;

	public static readonly DependencyProperty BackwardWipeProperty;

	public Point TransitionOrigin
	{
		get
		{
			return (Point)GetValue(TransitionOriginProperty);
		}
		set
		{
			SetValue(TransitionOriginProperty, value);
		}
	}

	public TransitionerSlideState State
	{
		get
		{
			return (TransitionerSlideState)GetValue(StateProperty);
		}
		set
		{
			SetValue(StateProperty, value);
		}
	}

	public ITransitionWipe ForwardWipe
	{
		get
		{
			return (ITransitionWipe)GetValue(ForwardWipeProperty);
		}
		set
		{
			SetValue(ForwardWipeProperty, value);
		}
	}

	public ITransitionWipe BackwardWipe
	{
		get
		{
			return (ITransitionWipe)GetValue(BackwardWipeProperty);
		}
		set
		{
			SetValue(BackwardWipeProperty, value);
		}
	}

	static TransitionerSlide()
	{
		TransitionOriginProperty = DependencyProperty.Register("TransitionOrigin", typeof(Point), typeof(Transitioner), new PropertyMetadata(new Point(0.5, 0.5)));
		InTransitionFinished = EventManager.RegisterRoutedEvent("InTransitionFinished", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(TransitionerSlide));
		StateProperty = DependencyProperty.Register("State", typeof(TransitionerSlideState), typeof(TransitionerSlide), new PropertyMetadata(TransitionerSlideState.None, StatePropertyChangedCallback));
		ForwardWipeProperty = DependencyProperty.Register("ForwardWipe", typeof(ITransitionWipe), typeof(TransitionerSlide), new PropertyMetadata(new CircleWipe()));
		BackwardWipeProperty = DependencyProperty.Register("BackwardWipe", typeof(ITransitionWipe), typeof(TransitionerSlide), new PropertyMetadata(new SlideOutWipe()));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(TransitionerSlide), new FrameworkPropertyMetadata(typeof(TransitionerSlide)));
	}

	protected void OnInTransitionFinished(RoutedEventArgs e)
	{
		RaiseEvent(e);
	}

	private static void StatePropertyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		((TransitionerSlide)d).AnimateToState();
	}

	private void AnimateToState()
	{
		if (State == TransitionerSlideState.Current)
		{
			RunOpeningEffects();
		}
	}
}
