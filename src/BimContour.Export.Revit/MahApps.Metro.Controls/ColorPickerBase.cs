using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace MahApps.Metro.Controls;

[DefaultEvent("SelectedColorChanged")]
internal class ColorPickerBase : Control
{
	protected bool ColorIsUpdating;

	protected bool UpdateHsvValues = true;

	public static readonly DependencyProperty SelectedColorProperty = DependencyProperty.Register("SelectedColor", typeof(Color?), typeof(ColorPickerBase), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnSelectedColorPropertyChanged, CoerceSelectedColorProperty));

	public static readonly DependencyProperty DefaultColorProperty = DependencyProperty.Register("DefaultColor", typeof(Color?), typeof(ColorPickerBase), new FrameworkPropertyMetadata(null, OnDefaultColorPropertyChanged));

	private static readonly DependencyPropertyKey SelectedHSVColorPropertyKey = DependencyProperty.RegisterReadOnly("SelectedHSVColor", typeof(HSVColor), typeof(ColorPickerBase), new PropertyMetadata(new HSVColor(Colors.Black)));

	public static readonly DependencyProperty SelectedHSVColorProperty = SelectedHSVColorPropertyKey.DependencyProperty;

	public static readonly DependencyProperty ColorNameProperty = DependencyProperty.Register("ColorName", typeof(string), typeof(ColorPickerBase), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnColorNamePropertyChanged));

	public static readonly DependencyProperty ColorNamesDictionaryProperty = DependencyProperty.Register("ColorNamesDictionary", typeof(Dictionary<Color?, string>), typeof(ColorPickerBase), new PropertyMetadata(null));

	public static readonly DependencyProperty AProperty = DependencyProperty.Register("A", typeof(byte), typeof(ColorPickerBase), new FrameworkPropertyMetadata(byte.MaxValue, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnColorChannelChanged));

	public static readonly DependencyProperty RProperty = DependencyProperty.Register("R", typeof(byte), typeof(ColorPickerBase), new FrameworkPropertyMetadata((byte)0, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnColorChannelChanged));

	public static readonly DependencyProperty GProperty = DependencyProperty.Register("G", typeof(byte), typeof(ColorPickerBase), new FrameworkPropertyMetadata((byte)0, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnColorChannelChanged));

	public static readonly DependencyProperty BProperty = DependencyProperty.Register("B", typeof(byte), typeof(ColorPickerBase), new FrameworkPropertyMetadata((byte)0, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnColorChannelChanged));

	public static readonly DependencyProperty HueProperty = DependencyProperty.Register("Hue", typeof(double), typeof(ColorPickerBase), new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnHSVValuesChanged));

	public static readonly DependencyProperty SaturationProperty = DependencyProperty.Register("Saturation", typeof(double), typeof(ColorPickerBase), new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnHSVValuesChanged));

	public static readonly DependencyProperty ValueProperty = DependencyProperty.Register("Value", typeof(double), typeof(ColorPickerBase), new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnHSVValuesChanged));

	public static readonly DependencyProperty LabelAlphaChannelProperty = DependencyProperty.Register("LabelAlphaChannel", typeof(object), typeof(ColorPickerBase), new PropertyMetadata("A"));

	public static readonly DependencyProperty LabelRedChannelProperty = DependencyProperty.Register("LabelRedChannel", typeof(object), typeof(ColorPickerBase), new PropertyMetadata("R"));

	public static readonly DependencyProperty LabelGreenChannelProperty = DependencyProperty.Register("LabelGreenChannel", typeof(object), typeof(ColorPickerBase), new PropertyMetadata("G"));

	public static readonly DependencyProperty LabelBlueChannelProperty = DependencyProperty.Register("LabelBlueChannel", typeof(object), typeof(ColorPickerBase), new PropertyMetadata("B"));

	public static readonly DependencyProperty LabelColorPreviewProperty = DependencyProperty.Register("LabelColorPreview", typeof(object), typeof(ColorPickerBase), new PropertyMetadata("Preview"));

	public static readonly DependencyProperty LabelHueChannelProperty = DependencyProperty.Register("LabelHueChannel", typeof(object), typeof(ColorPickerBase), new PropertyMetadata("H"));

	public static readonly DependencyProperty LabelSaturationChannelProperty = DependencyProperty.Register("LabelSaturationChannel", typeof(object), typeof(ColorPickerBase), new PropertyMetadata("S"));

	public static readonly DependencyProperty LabelValueChannelProperty = DependencyProperty.Register("LabelValueChannel", typeof(object), typeof(ColorPickerBase), new PropertyMetadata("V"));

	public static readonly DependencyProperty LabelColorNameProperty = DependencyProperty.Register("LabelColorName", typeof(object), typeof(ColorPickerBase), new PropertyMetadata("Name"));

	public static readonly RoutedEvent SelectedColorChangedEvent = EventManager.RegisterRoutedEvent("SelectedColorChanged", RoutingStrategy.Bubble, typeof(RoutedPropertyChangedEventHandler<Color?>), typeof(ColorPickerBase));

	public Color? SelectedColor
	{
		get
		{
			return (Color?)GetValue(SelectedColorProperty);
		}
		set
		{
			SetValue(SelectedColorProperty, value);
		}
	}

	public Color? DefaultColor
	{
		get
		{
			return (Color?)GetValue(DefaultColorProperty);
		}
		set
		{
			SetValue(DefaultColorProperty, value);
		}
	}

	public HSVColor SelectedHSVColor => (HSVColor)GetValue(SelectedHSVColorProperty);

	public string ColorName
	{
		get
		{
			return (string)GetValue(ColorNameProperty);
		}
		set
		{
			SetValue(ColorNameProperty, value);
		}
	}

	public Dictionary<Color?, string> ColorNamesDictionary
	{
		get
		{
			return (Dictionary<Color?, string>)GetValue(ColorNamesDictionaryProperty);
		}
		set
		{
			SetValue(ColorNamesDictionaryProperty, value);
		}
	}

	public byte A
	{
		get
		{
			return (byte)GetValue(AProperty);
		}
		set
		{
			SetValue(AProperty, value);
		}
	}

	public byte R
	{
		get
		{
			return (byte)GetValue(RProperty);
		}
		set
		{
			SetValue(RProperty, value);
		}
	}

	public byte G
	{
		get
		{
			return (byte)GetValue(GProperty);
		}
		set
		{
			SetValue(GProperty, value);
		}
	}

	public byte B
	{
		get
		{
			return (byte)GetValue(BProperty);
		}
		set
		{
			SetValue(BProperty, value);
		}
	}

	public double Hue
	{
		get
		{
			return (double)GetValue(HueProperty);
		}
		set
		{
			SetValue(HueProperty, value);
		}
	}

	public double Saturation
	{
		get
		{
			return (double)GetValue(SaturationProperty);
		}
		set
		{
			SetValue(SaturationProperty, value);
		}
	}

	public double Value
	{
		get
		{
			return (double)GetValue(ValueProperty);
		}
		set
		{
			SetValue(ValueProperty, value);
		}
	}

	public object LabelAlphaChannel
	{
		get
		{
			return GetValue(LabelAlphaChannelProperty);
		}
		set
		{
			SetValue(LabelAlphaChannelProperty, value);
		}
	}

	public object LabelRedChannel
	{
		get
		{
			return GetValue(LabelRedChannelProperty);
		}
		set
		{
			SetValue(LabelRedChannelProperty, value);
		}
	}

	public object LabelGreenChannel
	{
		get
		{
			return GetValue(LabelGreenChannelProperty);
		}
		set
		{
			SetValue(LabelGreenChannelProperty, value);
		}
	}

	public object LabelBlueChannel
	{
		get
		{
			return GetValue(LabelBlueChannelProperty);
		}
		set
		{
			SetValue(LabelBlueChannelProperty, value);
		}
	}

	public object LabelColorPreview
	{
		get
		{
			return GetValue(LabelColorPreviewProperty);
		}
		set
		{
			SetValue(LabelColorPreviewProperty, value);
		}
	}

	public object LabelHueChannel
	{
		get
		{
			return GetValue(LabelHueChannelProperty);
		}
		set
		{
			SetValue(LabelHueChannelProperty, value);
		}
	}

	public object LabelSaturationChannel
	{
		get
		{
			return GetValue(LabelSaturationChannelProperty);
		}
		set
		{
			SetValue(LabelSaturationChannelProperty, value);
		}
	}

	public object LabelValueChannel
	{
		get
		{
			return GetValue(LabelValueChannelProperty);
		}
		set
		{
			SetValue(LabelValueChannelProperty, value);
		}
	}

	public object LabelColorName
	{
		get
		{
			return GetValue(LabelColorNameProperty);
		}
		set
		{
			SetValue(LabelColorNameProperty, value);
		}
	}

	public event RoutedPropertyChangedEventHandler<Color?> SelectedColorChanged
	{
		add
		{
			AddHandler(SelectedColorChangedEvent, value);
		}
		remove
		{
			RemoveHandler(SelectedColorChangedEvent, value);
		}
	}

	private static void OnSelectedColorPropertyChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
	{
		if (dependencyObject is ColorPickerBase colorPickerBase && e.OldValue != e.NewValue && !colorPickerBase.ColorIsUpdating)
		{
			colorPickerBase.ColorIsUpdating = true;
			colorPickerBase.OnSelectedColorChanged(e.OldValue as Color?, (e.NewValue as Color?) ?? colorPickerBase.DefaultColor);
			colorPickerBase.ColorIsUpdating = false;
		}
	}

	private static object CoerceSelectedColorProperty(DependencyObject dependencyObject, object basevalue)
	{
		if (dependencyObject is ColorPickerBase colorPickerBase && basevalue == null)
		{
			basevalue = colorPickerBase.DefaultColor;
		}
		return basevalue;
	}

	private static void OnDefaultColorPropertyChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
	{
		if (dependencyObject is ColorPickerBase colorPickerBase && e.OldValue != e.NewValue)
		{
			colorPickerBase.SetCurrentValue(SelectedColorProperty, e.NewValue ?? ((object)colorPickerBase.SelectedColor));
		}
	}

	private static void OnColorNamePropertyChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
	{
		if (!(dependencyObject is ColorPickerBase { ColorIsUpdating: false } colorPickerBase))
		{
			return;
		}
		if (string.IsNullOrEmpty(e.NewValue?.ToString()))
		{
			colorPickerBase.SetCurrentValue(SelectedColorProperty, null);
			return;
		}
		Color? color = ColorHelper.ColorFromString(e.NewValue?.ToString(), colorPickerBase.ColorNamesDictionary);
		if (color.HasValue)
		{
			Color valueOrDefault = color.GetValueOrDefault();
			colorPickerBase.SetCurrentValue(SelectedColorProperty, valueOrDefault);
			return;
		}
		throw new InvalidCastException("Cannot convert the given input to a valid color");
	}

	private static void OnHSVValuesChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
	{
		if (dependencyObject is ColorPickerBase { ColorIsUpdating: false } colorPickerBase)
		{
			HSVColor hSVColor = new HSVColor((double)(int)colorPickerBase.A / 255.0, colorPickerBase.Hue, colorPickerBase.Saturation, colorPickerBase.Value);
			colorPickerBase.UpdateHsvValues = false;
			colorPickerBase.SetCurrentValue(SelectedColorProperty, hSVColor.ToColor());
			colorPickerBase.SetValue(SelectedHSVColorPropertyKey, hSVColor);
			colorPickerBase.UpdateHsvValues = true;
		}
	}

	internal virtual void OnSelectedColorChanged(Color? oldValue, Color? newValue)
	{
		SetCurrentValue(ColorNameProperty, ColorHelper.GetColorName(newValue, ColorNamesDictionary));
		if (newValue.HasValue)
		{
			Color value = newValue.Value;
			if (UpdateHsvValues)
			{
				HSVColor hSVColor = new HSVColor(value);
				SetCurrentValue(HueProperty, hSVColor.Hue);
				SetCurrentValue(SaturationProperty, hSVColor.Saturation);
				SetCurrentValue(ValueProperty, hSVColor.Value);
			}
			SetValue(SelectedHSVColorPropertyKey, new HSVColor((double)(int)A / 255.0, Hue, Saturation, Value));
			SetCurrentValue(AProperty, value.A);
			SetCurrentValue(RProperty, value.R);
			SetCurrentValue(GProperty, value.G);
			SetCurrentValue(BProperty, value.B);
		}
		RaiseEvent(new RoutedPropertyChangedEventArgs<Color?>(oldValue, newValue, SelectedColorChangedEvent));
	}

	internal static void OnColorChannelChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
	{
		if (dependencyObject is ColorPickerBase { ColorIsUpdating: false } colorPickerBase)
		{
			colorPickerBase.SetCurrentValue(SelectedColorProperty, Color.FromArgb(colorPickerBase.A, colorPickerBase.R, colorPickerBase.G, colorPickerBase.B));
		}
	}
}
