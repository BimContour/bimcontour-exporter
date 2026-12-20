using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using MahApps.Metro.ValueBoxes;

namespace MahApps.Metro.Controls;

[TemplateVisualState(Name = "Large", GroupName = "SizeStates")]
[TemplateVisualState(Name = "Small", GroupName = "SizeStates")]
[TemplateVisualState(Name = "Inactive", GroupName = "ActiveStates")]
[TemplateVisualState(Name = "Active", GroupName = "ActiveStates")]
internal class ProgressRing : Control
{
	private static readonly DependencyPropertyKey BindableWidthPropertyKey;

	public static readonly DependencyProperty BindableWidthProperty;

	public static readonly DependencyProperty IsActiveProperty;

	public static readonly DependencyProperty IsLargeProperty;

	private static readonly DependencyPropertyKey MaxSideLengthPropertyKey;

	public static readonly DependencyProperty MaxSideLengthProperty;

	private static readonly DependencyPropertyKey EllipseDiameterPropertyKey;

	public static readonly DependencyProperty EllipseDiameterProperty;

	private static readonly DependencyPropertyKey EllipseOffsetPropertyKey;

	public static readonly DependencyProperty EllipseOffsetProperty;

	public static readonly DependencyProperty EllipseDiameterScaleProperty;

	private List<Action> deferredActions = new List<Action>();

	public double BindableWidth
	{
		get
		{
			return (double)GetValue(BindableWidthProperty);
		}
		protected set
		{
			SetValue(BindableWidthPropertyKey, value);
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
			SetValue(IsActiveProperty, BooleanBoxes.Box(value));
		}
	}

	public bool IsLarge
	{
		get
		{
			return (bool)GetValue(IsLargeProperty);
		}
		set
		{
			SetValue(IsLargeProperty, BooleanBoxes.Box(value));
		}
	}

	public double MaxSideLength
	{
		get
		{
			return (double)GetValue(MaxSideLengthProperty);
		}
		protected set
		{
			SetValue(MaxSideLengthPropertyKey, value);
		}
	}

	public double EllipseDiameter
	{
		get
		{
			return (double)GetValue(EllipseDiameterProperty);
		}
		protected set
		{
			SetValue(EllipseDiameterPropertyKey, value);
		}
	}

	public Thickness EllipseOffset
	{
		get
		{
			return (Thickness)GetValue(EllipseOffsetProperty);
		}
		protected set
		{
			SetValue(EllipseOffsetPropertyKey, value);
		}
	}

	public double EllipseDiameterScale
	{
		get
		{
			return (double)GetValue(EllipseDiameterScaleProperty);
		}
		set
		{
			SetValue(EllipseDiameterScaleProperty, value);
		}
	}

	static ProgressRing()
	{
		BindableWidthPropertyKey = DependencyProperty.RegisterReadOnly("BindableWidth", typeof(double), typeof(ProgressRing), new PropertyMetadata(0.0, OnBindableWidthPropertyChanged));
		BindableWidthProperty = BindableWidthPropertyKey.DependencyProperty;
		IsActiveProperty = DependencyProperty.Register("IsActive", typeof(bool), typeof(ProgressRing), new PropertyMetadata(BooleanBoxes.TrueBox, OnIsActivePropertyChanged));
		IsLargeProperty = DependencyProperty.Register("IsLarge", typeof(bool), typeof(ProgressRing), new PropertyMetadata(BooleanBoxes.TrueBox, OnIsLargePropertyChanged));
		MaxSideLengthPropertyKey = DependencyProperty.RegisterReadOnly("MaxSideLength", typeof(double), typeof(ProgressRing), new PropertyMetadata(0.0));
		MaxSideLengthProperty = MaxSideLengthPropertyKey.DependencyProperty;
		EllipseDiameterPropertyKey = DependencyProperty.RegisterReadOnly("EllipseDiameter", typeof(double), typeof(ProgressRing), new PropertyMetadata(0.0));
		EllipseDiameterProperty = EllipseDiameterPropertyKey.DependencyProperty;
		EllipseOffsetPropertyKey = DependencyProperty.RegisterReadOnly("EllipseOffset", typeof(Thickness), typeof(ProgressRing), new PropertyMetadata(default(Thickness)));
		EllipseOffsetProperty = EllipseOffsetPropertyKey.DependencyProperty;
		EllipseDiameterScaleProperty = DependencyProperty.Register("EllipseDiameterScale", typeof(double), typeof(ProgressRing), new PropertyMetadata(1.0));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(ProgressRing), new FrameworkPropertyMetadata(typeof(ProgressRing)));
		UIElement.VisibilityProperty.OverrideMetadata(typeof(ProgressRing), new FrameworkPropertyMetadata((DependencyObject ringObject, DependencyPropertyChangedEventArgs e) =>
		{
			if (e.NewValue != e.OldValue && ringObject is ProgressRing progressRing)
			{
				progressRing.SetCurrentValue(IsActiveProperty, BooleanBoxes.Box((Visibility)e.NewValue == Visibility.Visible));
			}
		}));
	}

	public ProgressRing()
	{
		SizeChanged += OnSizeChanged;
	}

	private static void OnBindableWidthPropertyChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs)
	{
		ProgressRing ring = dependencyObject as ProgressRing;
		if (ring != null)
		{
			Action action = () =>
			{
				ring.SetEllipseDiameter((double)dependencyPropertyChangedEventArgs.NewValue);
				ring.SetEllipseOffset((double)dependencyPropertyChangedEventArgs.NewValue);
				ring.SetMaxSideLength((double)dependencyPropertyChangedEventArgs.NewValue);
			};
			if (ring.deferredActions != null)
			{
				ring.deferredActions.Add(action);
			}
			else
			{
				action();
			}
		}
	}

	private void SetMaxSideLength(double width)
	{
		SetValue(MaxSideLengthPropertyKey, (width <= 20.0) ? 20.0 : width);
	}

	private void SetEllipseDiameter(double width)
	{
		SetValue(EllipseDiameterPropertyKey, width / 8.0 * EllipseDiameterScale);
	}

	private void SetEllipseOffset(double width)
	{
		SetValue(EllipseOffsetPropertyKey, new Thickness(0.0, width / 2.0, 0.0, 0.0));
	}

	private static void OnIsLargePropertyChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs)
	{
		if (dependencyObject is ProgressRing progressRing)
		{
			progressRing.UpdateLargeState();
		}
	}

	private void UpdateLargeState()
	{
		Action action = ((!IsLarge) ? ((Action)(() =>
		{
			VisualStateManager.GoToState(this, "Small", useTransitions: true);
		})) : ((Action)(() =>
		{
			VisualStateManager.GoToState(this, "Large", useTransitions: true);
		})));
		if (deferredActions != null)
		{
			deferredActions.Add(action);
		}
		else
		{
			action();
		}
	}

	private void OnSizeChanged(object sender, SizeChangedEventArgs sizeChangedEventArgs)
	{
		SetValue(BindableWidthPropertyKey, ActualWidth);
	}

	private static void OnIsActivePropertyChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs)
	{
		if (dependencyObject is ProgressRing progressRing)
		{
			progressRing.UpdateActiveState();
		}
	}

	private void UpdateActiveState()
	{
		Action action = ((!IsActive) ? ((Action)(() =>
		{
			VisualStateManager.GoToState(this, "Inactive", useTransitions: true);
		})) : ((Action)(() =>
		{
			VisualStateManager.GoToState(this, "Active", useTransitions: true);
		})));
		if (deferredActions != null)
		{
			deferredActions.Add(action);
		}
		else
		{
			action();
		}
	}

	public override void OnApplyTemplate()
	{
		UpdateLargeState();
		UpdateActiveState();
		base.OnApplyTemplate();
		if (deferredActions != null)
		{
			foreach (Action deferredAction in deferredActions)
			{
				deferredAction();
			}
		}
		deferredActions = null;
	}
}
