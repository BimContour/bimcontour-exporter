using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;

namespace MahApps.Metro.Controls;

internal class SliderHelper
{
	public static readonly DependencyProperty ThumbFillBrushProperty = DependencyProperty.RegisterAttached("ThumbFillBrush", typeof(Brush), typeof(SliderHelper), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.Inherits));

	public static readonly DependencyProperty ThumbFillHoverBrushProperty = DependencyProperty.RegisterAttached("ThumbFillHoverBrush", typeof(Brush), typeof(SliderHelper), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.Inherits));

	public static readonly DependencyProperty ThumbFillPressedBrushProperty = DependencyProperty.RegisterAttached("ThumbFillPressedBrush", typeof(Brush), typeof(SliderHelper), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.Inherits));

	public static readonly DependencyProperty ThumbFillDisabledBrushProperty = DependencyProperty.RegisterAttached("ThumbFillDisabledBrush", typeof(Brush), typeof(SliderHelper), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.Inherits));

	public static readonly DependencyProperty TrackFillBrushProperty = DependencyProperty.RegisterAttached("TrackFillBrush", typeof(Brush), typeof(SliderHelper), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.Inherits));

	public static readonly DependencyProperty TrackFillHoverBrushProperty = DependencyProperty.RegisterAttached("TrackFillHoverBrush", typeof(Brush), typeof(SliderHelper), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.Inherits));

	public static readonly DependencyProperty TrackFillPressedBrushProperty = DependencyProperty.RegisterAttached("TrackFillPressedBrush", typeof(Brush), typeof(SliderHelper), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.Inherits));

	public static readonly DependencyProperty TrackFillDisabledBrushProperty = DependencyProperty.RegisterAttached("TrackFillDisabledBrush", typeof(Brush), typeof(SliderHelper), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.Inherits));

	public static readonly DependencyProperty TrackValueFillBrushProperty = DependencyProperty.RegisterAttached("TrackValueFillBrush", typeof(Brush), typeof(SliderHelper), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.Inherits));

	public static readonly DependencyProperty TrackValueFillHoverBrushProperty = DependencyProperty.RegisterAttached("TrackValueFillHoverBrush", typeof(Brush), typeof(SliderHelper), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.Inherits));

	public static readonly DependencyProperty TrackValueFillPressedBrushProperty = DependencyProperty.RegisterAttached("TrackValueFillPressedBrush", typeof(Brush), typeof(SliderHelper), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.Inherits));

	public static readonly DependencyProperty TrackValueFillDisabledBrushProperty = DependencyProperty.RegisterAttached("TrackValueFillDisabledBrush", typeof(Brush), typeof(SliderHelper), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.Inherits));

	public static readonly DependencyProperty ChangeValueByProperty = DependencyProperty.RegisterAttached("ChangeValueBy", typeof(MouseWheelChange), typeof(SliderHelper), new PropertyMetadata(MouseWheelChange.SmallChange));

	public static readonly DependencyProperty EnableMouseWheelProperty = DependencyProperty.RegisterAttached("EnableMouseWheel", typeof(MouseWheelState), typeof(SliderHelper), new PropertyMetadata(MouseWheelState.None, OnEnableMouseWheelChanged));

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(Slider))]
	[AttachedPropertyBrowsableForType(typeof(RangeSlider))]
	public static Brush GetThumbFillBrush(UIElement element)
	{
		return (Brush)element.GetValue(ThumbFillBrushProperty);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(Slider))]
	[AttachedPropertyBrowsableForType(typeof(RangeSlider))]
	public static void SetThumbFillBrush(UIElement element, Brush value)
	{
		element.SetValue(ThumbFillBrushProperty, value);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(Slider))]
	[AttachedPropertyBrowsableForType(typeof(RangeSlider))]
	public static Brush GetThumbFillHoverBrush(UIElement element)
	{
		return (Brush)element.GetValue(ThumbFillHoverBrushProperty);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(Slider))]
	[AttachedPropertyBrowsableForType(typeof(RangeSlider))]
	public static void SetThumbFillHoverBrush(UIElement element, Brush value)
	{
		element.SetValue(ThumbFillHoverBrushProperty, value);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(Slider))]
	[AttachedPropertyBrowsableForType(typeof(RangeSlider))]
	public static Brush GetThumbFillPressedBrush(UIElement element)
	{
		return (Brush)element.GetValue(ThumbFillPressedBrushProperty);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(Slider))]
	[AttachedPropertyBrowsableForType(typeof(RangeSlider))]
	public static void SetThumbFillPressedBrush(UIElement element, Brush value)
	{
		element.SetValue(ThumbFillPressedBrushProperty, value);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(Slider))]
	[AttachedPropertyBrowsableForType(typeof(RangeSlider))]
	public static Brush GetThumbFillDisabledBrush(UIElement element)
	{
		return (Brush)element.GetValue(ThumbFillDisabledBrushProperty);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(Slider))]
	[AttachedPropertyBrowsableForType(typeof(RangeSlider))]
	public static void SetThumbFillDisabledBrush(UIElement element, Brush value)
	{
		element.SetValue(ThumbFillDisabledBrushProperty, value);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(Slider))]
	[AttachedPropertyBrowsableForType(typeof(RangeSlider))]
	public static Brush GetTrackFillBrush(UIElement element)
	{
		return (Brush)element.GetValue(TrackFillBrushProperty);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(Slider))]
	[AttachedPropertyBrowsableForType(typeof(RangeSlider))]
	public static void SetTrackFillBrush(UIElement element, Brush value)
	{
		element.SetValue(TrackFillBrushProperty, value);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(Slider))]
	[AttachedPropertyBrowsableForType(typeof(RangeSlider))]
	public static Brush GetTrackFillHoverBrush(UIElement element)
	{
		return (Brush)element.GetValue(TrackFillHoverBrushProperty);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(Slider))]
	[AttachedPropertyBrowsableForType(typeof(RangeSlider))]
	public static void SetTrackFillHoverBrush(UIElement element, Brush value)
	{
		element.SetValue(TrackFillHoverBrushProperty, value);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(Slider))]
	[AttachedPropertyBrowsableForType(typeof(RangeSlider))]
	public static Brush GetTrackFillPressedBrush(UIElement element)
	{
		return (Brush)element.GetValue(TrackFillPressedBrushProperty);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(Slider))]
	[AttachedPropertyBrowsableForType(typeof(RangeSlider))]
	public static void SetTrackFillPressedBrush(UIElement element, Brush value)
	{
		element.SetValue(TrackFillPressedBrushProperty, value);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(Slider))]
	[AttachedPropertyBrowsableForType(typeof(RangeSlider))]
	public static Brush GetTrackFillDisabledBrush(UIElement element)
	{
		return (Brush)element.GetValue(TrackFillDisabledBrushProperty);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(Slider))]
	[AttachedPropertyBrowsableForType(typeof(RangeSlider))]
	public static void SetTrackFillDisabledBrush(UIElement element, Brush value)
	{
		element.SetValue(TrackFillDisabledBrushProperty, value);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(Slider))]
	[AttachedPropertyBrowsableForType(typeof(RangeSlider))]
	public static Brush GetTrackValueFillBrush(UIElement element)
	{
		return (Brush)element.GetValue(TrackValueFillBrushProperty);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(Slider))]
	[AttachedPropertyBrowsableForType(typeof(RangeSlider))]
	public static void SetTrackValueFillBrush(UIElement element, Brush value)
	{
		element.SetValue(TrackValueFillBrushProperty, value);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(Slider))]
	[AttachedPropertyBrowsableForType(typeof(RangeSlider))]
	public static Brush GetTrackValueFillHoverBrush(UIElement element)
	{
		return (Brush)element.GetValue(TrackValueFillHoverBrushProperty);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(Slider))]
	[AttachedPropertyBrowsableForType(typeof(RangeSlider))]
	public static void SetTrackValueFillHoverBrush(UIElement element, Brush value)
	{
		element.SetValue(TrackValueFillHoverBrushProperty, value);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(Slider))]
	[AttachedPropertyBrowsableForType(typeof(RangeSlider))]
	public static Brush GetTrackValueFillPressedBrush(UIElement element)
	{
		return (Brush)element.GetValue(TrackValueFillPressedBrushProperty);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(Slider))]
	[AttachedPropertyBrowsableForType(typeof(RangeSlider))]
	public static void SetTrackValueFillPressedBrush(UIElement element, Brush value)
	{
		element.SetValue(TrackValueFillPressedBrushProperty, value);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(Slider))]
	[AttachedPropertyBrowsableForType(typeof(RangeSlider))]
	public static Brush GetTrackValueFillDisabledBrush(UIElement element)
	{
		return (Brush)element.GetValue(TrackValueFillDisabledBrushProperty);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(Slider))]
	[AttachedPropertyBrowsableForType(typeof(RangeSlider))]
	public static void SetTrackValueFillDisabledBrush(UIElement element, Brush value)
	{
		element.SetValue(TrackValueFillDisabledBrushProperty, value);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(Slider))]
	[AttachedPropertyBrowsableForType(typeof(RangeSlider))]
	public static MouseWheelChange GetChangeValueBy(UIElement element)
	{
		return (MouseWheelChange)element.GetValue(ChangeValueByProperty);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(Slider))]
	[AttachedPropertyBrowsableForType(typeof(RangeSlider))]
	public static void SetChangeValueBy(UIElement element, MouseWheelChange value)
	{
		element.SetValue(ChangeValueByProperty, value);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(Slider))]
	[AttachedPropertyBrowsableForType(typeof(RangeSlider))]
	public static MouseWheelState GetEnableMouseWheel(UIElement element)
	{
		return (MouseWheelState)element.GetValue(EnableMouseWheelProperty);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(Slider))]
	[AttachedPropertyBrowsableForType(typeof(RangeSlider))]
	public static void SetEnableMouseWheel(UIElement element, MouseWheelState value)
	{
		element.SetValue(EnableMouseWheelProperty, value);
	}

	private static void OnEnableMouseWheelChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (e.NewValue == e.OldValue)
		{
			return;
		}
		if (d is Slider)
		{
			Slider slider = (Slider)d;
			slider.PreviewMouseWheel -= OnSliderPreviewMouseWheel;
			if ((MouseWheelState)e.NewValue != MouseWheelState.None)
			{
				slider.PreviewMouseWheel += OnSliderPreviewMouseWheel;
			}
		}
		else if (d is RangeSlider)
		{
			RangeSlider rangeSlider = (RangeSlider)d;
			rangeSlider.PreviewMouseWheel -= OnRangeSliderPreviewMouseWheel;
			if ((MouseWheelState)e.NewValue != MouseWheelState.None)
			{
				rangeSlider.PreviewMouseWheel += OnRangeSliderPreviewMouseWheel;
			}
		}
	}

	internal static object ConstrainToRange(RangeBase rangeBase, double value)
	{
		double minimum = rangeBase.Minimum;
		if (value < minimum)
		{
			return minimum;
		}
		double maximum = rangeBase.Maximum;
		if (value > maximum)
		{
			return maximum;
		}
		return value;
	}

	private static void OnSliderPreviewMouseWheel(object sender, MouseWheelEventArgs e)
	{
		if (sender is Slider slider && (slider.IsFocused || MouseWheelState.MouseHover.Equals(slider.GetValue(EnableMouseWheelProperty))))
		{
			MouseWheelChange mouseWheelChange = (MouseWheelChange)slider.GetValue(ChangeValueByProperty);
			double num = ((mouseWheelChange == MouseWheelChange.LargeChange) ? slider.LargeChange : slider.SmallChange);
			double value = slider.Value;
			object value2 = ConstrainToRange(slider, (e.Delta > 0) ? (value + num) : (value - num));
			slider.SetCurrentValue(RangeBase.ValueProperty, value2);
			e.Handled = true;
		}
	}

	private static void OnRangeSliderPreviewMouseWheel(object sender, MouseWheelEventArgs e)
	{
		if (sender is RangeSlider rangeSlider && (rangeSlider.IsFocused || MouseWheelState.MouseHover.Equals(rangeSlider.GetValue(EnableMouseWheelProperty))))
		{
			MouseWheelChange mouseWheelChange = (MouseWheelChange)rangeSlider.GetValue(ChangeValueByProperty);
			double num = ((mouseWheelChange == MouseWheelChange.LargeChange) ? rangeSlider.LargeChange : rangeSlider.SmallChange);
			if (e.Delta > 0)
			{
				rangeSlider.SetCurrentValue(RangeSlider.UpperValueProperty, RangeSlider.CoerceUpperValue(rangeSlider, rangeSlider.UpperValue + num));
				rangeSlider.SetCurrentValue(RangeSlider.LowerValueProperty, RangeSlider.CoerceLowerValue(rangeSlider, rangeSlider.LowerValue + num));
			}
			else
			{
				rangeSlider.SetCurrentValue(RangeSlider.LowerValueProperty, RangeSlider.CoerceLowerValue(rangeSlider, rangeSlider.LowerValue - num));
				rangeSlider.SetCurrentValue(RangeSlider.UpperValueProperty, RangeSlider.CoerceUpperValue(rangeSlider, rangeSlider.UpperValue - num));
			}
			e.Handled = true;
		}
	}
}
