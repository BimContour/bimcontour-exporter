using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media.Animation;
using System.Windows.Threading;

namespace MaterialDesignThemes.Wpf;

[ContentProperty("Message")]
internal class Snackbar : Control
{
	private const string ActivateStoryboardName = "ActivateStoryboard";

	private const string DeactivateStoryboardName = "DeactivateStoryboard";

	private Action? _messageQueueRegistrationCleanUp;

	public static readonly DependencyProperty MessageProperty;

	public static readonly DependencyProperty MessageQueueProperty;

	public static readonly DependencyProperty IsActiveProperty;

	public static readonly RoutedEvent IsActiveChangedEvent;

	public static readonly RoutedEvent DeactivateStoryboardCompletedEvent;

	public static readonly DependencyProperty ActionButtonStyleProperty;

	public static readonly DependencyProperty ActionButtonPlacementProperty;

	public SnackbarMessage? Message
	{
		get
		{
			return (SnackbarMessage)GetValue(MessageProperty);
		}
		set
		{
			SetValue(MessageProperty, value);
		}
	}

	public SnackbarMessageQueue? MessageQueue
	{
		get
		{
			return (SnackbarMessageQueue)GetValue(MessageQueueProperty);
		}
		set
		{
			SetValue(MessageQueueProperty, value);
		}
	}

	public bool IsActive
	{
		get
		{
			return (bool)GetValue(IsActiveProperty);
		}
		set
		{
			SetValue(IsActiveProperty, value);
		}
	}

	public TimeSpan ActivateStoryboardDuration { get; private set; }

	public TimeSpan DeactivateStoryboardDuration { get; private set; }

	public Style? ActionButtonStyle
	{
		get
		{
			return (Style)GetValue(ActionButtonStyleProperty);
		}
		set
		{
			SetValue(ActionButtonStyleProperty, value);
		}
	}

	public SnackbarActionButtonPlacementMode ActionButtonPlacement
	{
		get
		{
			return (SnackbarActionButtonPlacementMode)GetValue(ActionButtonPlacementProperty);
		}
		set
		{
			SetValue(ActionButtonPlacementProperty, value);
		}
	}

	public event RoutedPropertyChangedEventHandler<bool> IsActiveChanged
	{
		add
		{
			AddHandler(IsActiveChangedEvent, value);
		}
		remove
		{
			RemoveHandler(IsActiveChangedEvent, value);
		}
	}

	public event RoutedPropertyChangedEventHandler<SnackbarMessage> DeactivateStoryboardCompleted
	{
		add
		{
			AddHandler(DeactivateStoryboardCompletedEvent, value);
		}
		remove
		{
			RemoveHandler(DeactivateStoryboardCompletedEvent, value);
		}
	}

	static Snackbar()
	{
		MessageProperty = DependencyProperty.Register("Message", typeof(SnackbarMessage), typeof(Snackbar), new PropertyMetadata((object)null));
		MessageQueueProperty = DependencyProperty.Register("MessageQueue", typeof(SnackbarMessageQueue), typeof(Snackbar), new PropertyMetadata(null, MessageQueuePropertyChangedCallback), MessageQueueValidateValueCallback);
		IsActiveProperty = DependencyProperty.Register("IsActive", typeof(bool), typeof(Snackbar), new PropertyMetadata(false, IsActivePropertyChangedCallback));
		IsActiveChangedEvent = EventManager.RegisterRoutedEvent("IsActiveChanged", RoutingStrategy.Bubble, typeof(RoutedPropertyChangedEventHandler<bool>), typeof(Snackbar));
		DeactivateStoryboardCompletedEvent = EventManager.RegisterRoutedEvent("DeactivateStoryboardCompleted", RoutingStrategy.Bubble, typeof(SnackbarMessageEventArgs), typeof(Snackbar));
		ActionButtonStyleProperty = DependencyProperty.Register("ActionButtonStyle", typeof(Style), typeof(Snackbar), new PropertyMetadata((object)null));
		ActionButtonPlacementProperty = DependencyProperty.Register("ActionButtonPlacement", typeof(SnackbarActionButtonPlacementMode), typeof(Snackbar), new PropertyMetadata(SnackbarActionButtonPlacementMode.Auto));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(Snackbar), new FrameworkPropertyMetadata(typeof(Snackbar)));
	}

	private static void MessageQueuePropertyChangedCallback(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs)
	{
		Snackbar snackbar = (Snackbar)dependencyObject;
		snackbar._messageQueueRegistrationCleanUp?.Invoke();
		snackbar._messageQueueRegistrationCleanUp = (dependencyPropertyChangedEventArgs.NewValue as SnackbarMessageQueue)?.Pair(snackbar);
	}

	private static bool MessageQueueValidateValueCallback(object value)
	{
		if (value == null || ((SnackbarMessageQueue)value).Dispatcher == Dispatcher.CurrentDispatcher)
		{
			return true;
		}
		throw new ArgumentException("SnackbarMessageQueue must be created by the same thread.", "value");
	}

	private static void OnIsActiveChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		Snackbar obj = d as Snackbar;
		RoutedPropertyChangedEventArgs<bool> e2 = new RoutedPropertyChangedEventArgs<bool>((bool)e.OldValue, (bool)e.NewValue)
		{
			RoutedEvent = IsActiveChangedEvent
		};
		obj?.RaiseEvent(e2);
	}

	private static void OnDeactivateStoryboardCompleted(IInputElement snackbar, SnackbarMessage message)
	{
		SnackbarMessageEventArgs e = new SnackbarMessageEventArgs(DeactivateStoryboardCompletedEvent, message);
		snackbar.RaiseEvent(e);
	}

	public override void OnApplyTemplate()
	{
		ActivateStoryboardDuration = GetStoryboardResourceDuration("ActivateStoryboard");
		DeactivateStoryboardDuration = GetStoryboardResourceDuration("DeactivateStoryboard");
		base.OnApplyTemplate();
	}

	private TimeSpan GetStoryboardResourceDuration(string resourceName)
	{
		Storyboard storyboard = (Template.Resources.Contains(resourceName) ? ((Storyboard)Template.Resources[resourceName]) : null);
		if (storyboard == null || !storyboard.Duration.HasTimeSpan)
		{
			return ((Func<TimeSpan>)(() => TimeSpan.Zero))();
		}
		return storyboard.Duration.TimeSpan;
	}

	private static void IsActivePropertyChangedCallback(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs)
	{
		OnIsActiveChanged(dependencyObject, dependencyPropertyChangedEventArgs);
		if (!(bool)dependencyPropertyChangedEventArgs.NewValue)
		{
			Snackbar snackbar = (Snackbar)dependencyObject;
			if (snackbar.Message != null)
			{
				DispatcherTimer dispatcherTimer = new DispatcherTimer();
				dispatcherTimer.Tag = new Tuple<Snackbar, SnackbarMessage>(snackbar, snackbar.Message);
				dispatcherTimer.Interval = snackbar.DeactivateStoryboardDuration;
				dispatcherTimer.Tick += DeactivateStoryboardDispatcherTimerOnTick;
				dispatcherTimer.Start();
			}
		}
	}

	private static void DeactivateStoryboardDispatcherTimerOnTick(object? sender, EventArgs eventArgs)
	{
		if (sender is DispatcherTimer dispatcherTimer)
		{
			dispatcherTimer.Stop();
			dispatcherTimer.Tick -= DeactivateStoryboardDispatcherTimerOnTick;
			Tuple<Snackbar, SnackbarMessage> tuple = (Tuple<Snackbar, SnackbarMessage>)dispatcherTimer.Tag;
			OnDeactivateStoryboardCompleted(tuple.Item1, tuple.Item2);
		}
	}
}
