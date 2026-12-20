using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;

namespace MaterialDesignThemes.Wpf;

[TemplateVisualState(GroupName = "CommonStates", Name = "Normal")]
[TemplateVisualState(GroupName = "CommonStates", Name = "MousePressed")]
[TemplateVisualState(GroupName = "CommonStates", Name = "MouseOut")]
internal class Ripple : ContentControl
{
	public const string TemplateStateNormal = "Normal";

	public const string TemplateStateMousePressed = "MousePressed";

	public const string TemplateStateMouseOut = "MouseOut";

	private static readonly HashSet<Ripple> PressedInstances;

	public static readonly DependencyProperty FeedbackProperty;

	private static readonly DependencyPropertyKey RippleSizePropertyKey;

	public static readonly DependencyProperty RippleSizeProperty;

	private static readonly DependencyPropertyKey RippleXPropertyKey;

	public static readonly DependencyProperty RippleXProperty;

	private static readonly DependencyPropertyKey RippleYPropertyKey;

	public static readonly DependencyProperty RippleYProperty;

	public static readonly DependencyProperty RecognizesAccessKeyProperty;

	public Brush? Feedback
	{
		get
		{
			return (Brush)GetValue(FeedbackProperty);
		}
		set
		{
			SetValue(FeedbackProperty, value);
		}
	}

	public double RippleSize
	{
		get
		{
			return (double)GetValue(RippleSizeProperty);
		}
		private set
		{
			SetValue(RippleSizePropertyKey, value);
		}
	}

	public double RippleX
	{
		get
		{
			return (double)GetValue(RippleXProperty);
		}
		private set
		{
			SetValue(RippleXPropertyKey, value);
		}
	}

	public double RippleY
	{
		get
		{
			return (double)GetValue(RippleYProperty);
		}
		private set
		{
			SetValue(RippleYPropertyKey, value);
		}
	}

	public bool RecognizesAccessKey
	{
		get
		{
			return (bool)GetValue(RecognizesAccessKeyProperty);
		}
		set
		{
			SetValue(RecognizesAccessKeyProperty, value);
		}
	}

	static Ripple()
	{
		PressedInstances = new HashSet<Ripple>();
		FeedbackProperty = DependencyProperty.Register("Feedback", typeof(Brush), typeof(Ripple), new PropertyMetadata((object)null));
		RippleSizePropertyKey = DependencyProperty.RegisterReadOnly("RippleSize", typeof(double), typeof(Ripple), new PropertyMetadata(0.0));
		RippleSizeProperty = RippleSizePropertyKey.DependencyProperty;
		RippleXPropertyKey = DependencyProperty.RegisterReadOnly("RippleX", typeof(double), typeof(Ripple), new PropertyMetadata(0.0));
		RippleXProperty = RippleXPropertyKey.DependencyProperty;
		RippleYPropertyKey = DependencyProperty.RegisterReadOnly("RippleY", typeof(double), typeof(Ripple), new PropertyMetadata(0.0));
		RippleYProperty = RippleYPropertyKey.DependencyProperty;
		RecognizesAccessKeyProperty = DependencyProperty.Register("RecognizesAccessKey", typeof(bool), typeof(Ripple), new PropertyMetadata(false));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(Ripple), new FrameworkPropertyMetadata(typeof(Ripple)));
		EventManager.RegisterClassHandler(typeof(ContentControl), Mouse.PreviewMouseUpEvent, new MouseButtonEventHandler(MouseButtonEventHandler), handledEventsToo: true);
		EventManager.RegisterClassHandler(typeof(ContentControl), Mouse.MouseMoveEvent, new MouseEventHandler(MouseMoveEventHandler), handledEventsToo: true);
		EventManager.RegisterClassHandler(typeof(Popup), Mouse.PreviewMouseUpEvent, new MouseButtonEventHandler(MouseButtonEventHandler), handledEventsToo: true);
		EventManager.RegisterClassHandler(typeof(Popup), Mouse.MouseMoveEvent, new MouseEventHandler(MouseMoveEventHandler), handledEventsToo: true);
	}

	public Ripple()
	{
		SizeChanged += OnSizeChanged;
	}

	private static void MouseButtonEventHandler(object sender, MouseButtonEventArgs e)
	{
		foreach (Ripple pressedInstance in PressedInstances)
		{
			if (pressedInstance.Template.FindName("ScaleTransform", pressedInstance) is ScaleTransform { ScaleX: var scaleX })
			{
				TimeSpan timeSpan = TimeSpan.FromMilliseconds(300.0 * (1.0 - scaleX));
				if (pressedInstance.Template.FindName("MousePressedToNormalScaleXKeyFrame", pressedInstance) is EasingDoubleKeyFrame easingDoubleKeyFrame)
				{
					easingDoubleKeyFrame.KeyTime = KeyTime.FromTimeSpan(timeSpan);
				}
				if (pressedInstance.Template.FindName("MousePressedToNormalScaleYKeyFrame", pressedInstance) is EasingDoubleKeyFrame easingDoubleKeyFrame2)
				{
					easingDoubleKeyFrame2.KeyTime = KeyTime.FromTimeSpan(timeSpan);
				}
			}
			VisualStateManager.GoToState(pressedInstance, "Normal", useTransitions: true);
		}
		PressedInstances.Clear();
	}

	private static void MouseMoveEventHandler(object sender, MouseEventArgs e)
	{
		if (!Dispatcher.CurrentDispatcher.CheckAccess())
		{
			return;
		}
		Dispatcher.CurrentDispatcher.Invoke(() =>
		{
			foreach (Ripple item in PressedInstances.ToList())
			{
				Point position = Mouse.GetPosition(item);
				if (position.X < 0.0 || position.Y < 0.0 || position.X >= item.ActualWidth || position.Y >= item.ActualHeight)
				{
					VisualStateManager.GoToState(item, "MouseOut", useTransitions: true);
					PressedInstances.Remove(item);
				}
			}
		});
	}

	protected override void OnPreviewMouseLeftButtonDown(MouseButtonEventArgs e)
	{
		if (RippleAssist.GetIsCentered(this))
		{
			if (Content is FrameworkElement frameworkElement)
			{
				Point point = frameworkElement.TransformToAncestor(this).Transform(new Point(0.0, 0.0));
				if (FlowDirection == FlowDirection.RightToLeft)
				{
					RippleX = point.X - frameworkElement.ActualWidth / 2.0 - RippleSize / 2.0;
				}
				else
				{
					RippleX = point.X + frameworkElement.ActualWidth / 2.0 - RippleSize / 2.0;
				}
				RippleY = point.Y + frameworkElement.ActualHeight / 2.0 - RippleSize / 2.0;
			}
			else
			{
				RippleX = ActualWidth / 2.0 - RippleSize / 2.0;
				RippleY = ActualHeight / 2.0 - RippleSize / 2.0;
			}
		}
		else
		{
			Point position = e.GetPosition(this);
			RippleX = position.X - RippleSize / 2.0;
			RippleY = position.Y - RippleSize / 2.0;
		}
		if (!RippleAssist.GetIsDisabled(this))
		{
			VisualStateManager.GoToState(this, "Normal", useTransitions: false);
			VisualStateManager.GoToState(this, "MousePressed", useTransitions: true);
			PressedInstances.Add(this);
		}
		base.OnPreviewMouseLeftButtonDown(e);
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		VisualStateManager.GoToState(this, "Normal", useTransitions: false);
	}

	private void OnSizeChanged(object sender, SizeChangedEventArgs sizeChangedEventArgs)
	{
		FrameworkElement frameworkElement = Content as FrameworkElement;
		double x;
		double x2;
		if (RippleAssist.GetIsCentered(this) && frameworkElement != null)
		{
			x = frameworkElement.ActualWidth;
			x2 = frameworkElement.ActualHeight;
		}
		else
		{
			x = sizeChangedEventArgs.NewSize.Width;
			x2 = sizeChangedEventArgs.NewSize.Height;
		}
		double num = Math.Sqrt(Math.Pow(x, 2.0) + Math.Pow(x2, 2.0));
		RippleSize = 2.0 * num * RippleAssist.GetRippleSizeMultiplier(this);
	}
}
