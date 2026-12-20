using System;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

namespace MaterialDesignThemes.Wpf;

[TemplatePart(Name = "PART_Thumb", Type = typeof(Thumb))]
internal class ClockItemButton : ToggleButton
{
	public const string ThumbPartName = "PART_Thumb";

	public static readonly DependencyProperty CentreXProperty = DependencyProperty.Register("CentreX", typeof(double), typeof(ClockItemButton), new PropertyMetadata(0.0));

	public static readonly DependencyProperty CentreYProperty = DependencyProperty.Register("CentreY", typeof(double), typeof(ClockItemButton), new PropertyMetadata(0.0));

	private static readonly DependencyPropertyKey XPropertyKey = DependencyProperty.RegisterReadOnly("X", typeof(double), typeof(ClockItemButton), new PropertyMetadata(0.0));

	public static readonly DependencyProperty XProperty = XPropertyKey.DependencyProperty;

	private static readonly DependencyPropertyKey YPropertyKey = DependencyProperty.RegisterReadOnly("Y", typeof(double), typeof(ClockItemButton), new PropertyMetadata(0.0));

	public static readonly DependencyProperty YProperty = YPropertyKey.DependencyProperty;

	private Thumb? _thumb;

	public static readonly RoutedEvent DragDeltaEvent = EventManager.RegisterRoutedEvent("DragDelta", RoutingStrategy.Bubble, typeof(DragDeltaEventHandler), typeof(ClockItemButton));

	public static readonly RoutedEvent DragStartedEvent = EventManager.RegisterRoutedEvent("DragStarted", RoutingStrategy.Bubble, typeof(DragStartedEventHandler), typeof(ClockItemButton));

	public static readonly RoutedEvent DragCompletedEvent = EventManager.RegisterRoutedEvent("DragCompleted", RoutingStrategy.Bubble, typeof(DragCompletedEventHandler), typeof(ClockItemButton));

	public double CentreX
	{
		get
		{
			return (double)GetValue(CentreXProperty);
		}
		set
		{
			SetValue(CentreXProperty, value);
		}
	}

	public double CentreY
	{
		get
		{
			return (double)GetValue(CentreYProperty);
		}
		set
		{
			SetValue(CentreYProperty, value);
		}
	}

	public double X
	{
		get
		{
			return (double)GetValue(XProperty);
		}
		private set
		{
			SetValue(XPropertyKey, value);
		}
	}

	public double Y
	{
		get
		{
			return (double)GetValue(YProperty);
		}
		private set
		{
			SetValue(YPropertyKey, value);
		}
	}

	public override void OnApplyTemplate()
	{
		if (_thumb != null)
		{
			_thumb.DragStarted -= ThumbOnDragStarted;
			_thumb.DragDelta -= ThumbOnDragDelta;
			_thumb.DragCompleted -= ThumbOnDragCompleted;
		}
		_thumb = GetTemplateChild("PART_Thumb") as Thumb;
		if (_thumb != null)
		{
			_thumb.DragStarted += ThumbOnDragStarted;
			_thumb.DragDelta += ThumbOnDragDelta;
			_thumb.DragCompleted += ThumbOnDragCompleted;
		}
		base.OnApplyTemplate();
	}

	private static void OnDragDelta(DependencyObject d, double horizontalChange, double verticalChange)
	{
		ClockItemButton clockItemButton = (ClockItemButton)d;
		DragDeltaEventArgs e = new DragDeltaEventArgs(horizontalChange, verticalChange)
		{
			RoutedEvent = DragDeltaEvent,
			Source = d
		};
		clockItemButton.RaiseEvent(e);
	}

	private static void OnDragStarted(DependencyObject d, double horizontalOffset, double verticalOffset)
	{
		ClockItemButton clockItemButton = (ClockItemButton)d;
		DragStartedEventArgs e = new DragStartedEventArgs(horizontalOffset, verticalOffset)
		{
			RoutedEvent = DragStartedEvent,
			Source = d
		};
		clockItemButton.RaiseEvent(e);
	}

	private static void OnDragCompleted(DependencyObject d, double horizontalChange, double verticalChange, bool canceled)
	{
		ClockItemButton clockItemButton = (ClockItemButton)d;
		DragCompletedEventArgs e = new DragCompletedEventArgs(horizontalChange, verticalChange, canceled)
		{
			RoutedEvent = DragCompletedEvent,
			Source = d
		};
		clockItemButton.RaiseEvent(e);
	}

	protected override void OnPreviewMouseLeftButtonDown(MouseButtonEventArgs e)
	{
		if (_thumb != null)
		{
			base.OnPreviewMouseLeftButtonDown(e);
			if (!IsChecked.HasValue || !IsChecked.Value)
			{
				OnToggle();
			}
		}
	}

	protected override void OnClick()
	{
		if (_thumb == null)
		{
			base.OnClick();
		}
	}

	private void ThumbOnDragStarted(object sender, DragStartedEventArgs dragStartedEventArgs)
	{
		OnDragStarted(this, CentreX + dragStartedEventArgs.HorizontalOffset - Width / 2.0, CentreY + dragStartedEventArgs.VerticalOffset - Height / 2.0);
	}

	private void ThumbOnDragDelta(object sender, DragDeltaEventArgs dragDeltaEventArgs)
	{
		OnDragDelta(this, dragDeltaEventArgs.HorizontalChange, dragDeltaEventArgs.VerticalChange);
	}

	private void ThumbOnDragCompleted(object sender, DragCompletedEventArgs dragCompletedEventArgs)
	{
		OnDragCompleted(this, dragCompletedEventArgs.HorizontalChange, dragCompletedEventArgs.VerticalChange, dragCompletedEventArgs.Canceled);
	}

	protected override Size ArrangeOverride(Size finalSize)
	{
		Dispatcher.BeginInvoke((Action)(() =>
		{
			X = CentreX - finalSize.Width / 2.0;
			Y = CentreY - finalSize.Height / 2.0;
		}));
		return base.ArrangeOverride(finalSize);
	}
}
