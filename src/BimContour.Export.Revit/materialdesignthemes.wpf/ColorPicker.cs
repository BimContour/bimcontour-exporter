using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using MaterialDesignColors.ColorManipulation;

namespace MaterialDesignThemes.Wpf;

[TemplatePart(Name = "PART_HueSlider", Type = typeof(Slider))]
[TemplatePart(Name = "PART_SaturationBrightnessPicker", Type = typeof(Canvas))]
[TemplatePart(Name = "PART_SaturationBrightnessPickerThumb", Type = typeof(Thumb))]
internal class ColorPicker : Control
{
	public const string HueSliderPartName = "PART_HueSlider";

	public const string SaturationBrightnessPickerPartName = "PART_SaturationBrightnessPicker";

	public const string SaturationBrightnessPickerThumbPartName = "PART_SaturationBrightnessPickerThumb";

	private Thumb? _saturationBrightnessThumb;

	private Canvas? _saturationBrightnessCanvas;

	private Slider? _hueSlider;

	public static readonly DependencyProperty ColorProperty;

	public static readonly RoutedEvent ColorChangedEvent;

	internal static readonly DependencyProperty HsbProperty;

	private bool _inCallback;

	public static readonly DependencyProperty HueSliderPositionProperty;

	public Color Color
	{
		get
		{
			return (Color)GetValue(ColorProperty);
		}
		set
		{
			SetValue(ColorProperty, value);
		}
	}

	internal Hsb Hsb
	{
		get
		{
			return (Hsb)GetValue(HsbProperty);
		}
		set
		{
			SetValue(HsbProperty, value);
		}
	}

	public Dock HueSliderPosition
	{
		get
		{
			return (Dock)GetValue(HueSliderPositionProperty);
		}
		set
		{
			SetValue(HueSliderPositionProperty, value);
		}
	}

	public event RoutedPropertyChangedEventHandler<Color> ColorChanged
	{
		add
		{
			AddHandler(ColorChangedEvent, value);
		}
		remove
		{
			RemoveHandler(ColorChangedEvent, value);
		}
	}

	static ColorPicker()
	{
		ColorProperty = DependencyProperty.Register("Color", typeof(Color), typeof(ColorPicker), new FrameworkPropertyMetadata(default(Color), FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, ColorPropertyChangedCallback));
		ColorChangedEvent = EventManager.RegisterRoutedEvent("Color", RoutingStrategy.Bubble, typeof(RoutedPropertyChangedEventHandler<Color>), typeof(ColorPicker));
		HsbProperty = DependencyProperty.Register("Hsb", typeof(Hsb), typeof(ColorPicker), new FrameworkPropertyMetadata(default(Hsb), FrameworkPropertyMetadataOptions.AffectsArrange | FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, HsbPropertyChangedCallback));
		HueSliderPositionProperty = DependencyProperty.Register("HueSliderPosition", typeof(Dock), typeof(ColorPicker), new PropertyMetadata(Dock.Bottom));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(ColorPicker), new FrameworkPropertyMetadata(typeof(ColorPicker)));
	}

	private static void ColorPropertyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ColorPicker colorPicker = (ColorPicker)d;
		if (!colorPicker._inCallback)
		{
			colorPicker._inCallback = true;
			colorPicker.SetCurrentValue(HsbProperty, ((Color)e.NewValue).ToHsb());
			RoutedPropertyChangedEventArgs<Color> e2 = new RoutedPropertyChangedEventArgs<Color>((Color)e.OldValue, (Color)e.NewValue)
			{
				RoutedEvent = ColorChangedEvent
			};
			colorPicker.RaiseEvent(e2);
			colorPicker._inCallback = false;
		}
	}

	private static void HsbPropertyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ColorPicker colorPicker = (ColorPicker)d;
		if (!colorPicker._inCallback)
		{
			colorPicker._inCallback = true;
			Color color = default;
			if (e.NewValue is Hsb hsv)
			{
				color = hsv.ToColor();
			}
			colorPicker.SetCurrentValue(ColorProperty, color);
			colorPicker._inCallback = false;
		}
	}

	public override void OnApplyTemplate()
	{
		if (_saturationBrightnessCanvas != null)
		{
			_saturationBrightnessCanvas.MouseDown -= SaturationBrightnessCanvasMouseDown;
			_saturationBrightnessCanvas.MouseMove -= SaturationBrightnessCanvasMouseMove;
			_saturationBrightnessCanvas.MouseUp -= SaturationBrightnessCanvasMouseUp;
		}
		_saturationBrightnessCanvas = GetTemplateChild("PART_SaturationBrightnessPicker") as Canvas;
		if (_saturationBrightnessCanvas != null)
		{
			_saturationBrightnessCanvas.MouseDown += SaturationBrightnessCanvasMouseDown;
			_saturationBrightnessCanvas.MouseMove += SaturationBrightnessCanvasMouseMove;
			_saturationBrightnessCanvas.MouseUp += SaturationBrightnessCanvasMouseUp;
		}
		if (_saturationBrightnessThumb != null)
		{
			_saturationBrightnessThumb.DragDelta -= SaturationBrightnessThumbDragDelta;
		}
		_saturationBrightnessThumb = GetTemplateChild("PART_SaturationBrightnessPickerThumb") as Thumb;
		if (_saturationBrightnessThumb != null)
		{
			_saturationBrightnessThumb.DragDelta += SaturationBrightnessThumbDragDelta;
		}
		if (_hueSlider != null)
		{
			_hueSlider.ValueChanged -= HueSliderOnValueChanged;
		}
		_hueSlider = GetTemplateChild("PART_HueSlider") as Slider;
		if (_hueSlider != null)
		{
			_hueSlider.ValueChanged += HueSliderOnValueChanged;
		}
		base.OnApplyTemplate();
	}

	private void HueSliderOnValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
	{
		Hsb hsb = Hsb;
		Hsb = new Hsb(e.NewValue, hsb.Saturation, hsb.Brightness);
	}

	private void SaturationBrightnessCanvasMouseDown(object sender, MouseButtonEventArgs e)
	{
		_saturationBrightnessThumb?.CaptureMouse();
	}

	private void SaturationBrightnessCanvasMouseMove(object sender, MouseEventArgs e)
	{
		if (Mouse.Captured != null && Mouse.Captured == _saturationBrightnessThumb && e.LeftButton == MouseButtonState.Pressed)
		{
			Point position = e.GetPosition(_saturationBrightnessCanvas);
			ApplyThumbPosition(position.X, position.Y);
		}
	}

	private void SaturationBrightnessCanvasMouseUp(object sender, MouseButtonEventArgs e)
	{
		_saturationBrightnessThumb?.ReleaseMouseCapture();
	}

	protected override Size ArrangeOverride(Size arrangeBounds)
	{
		Size result = base.ArrangeOverride(arrangeBounds);
		SetThumbLeft();
		SetThumbTop();
		return result;
	}

	private void SaturationBrightnessThumbDragDelta(object sender, DragDeltaEventArgs e)
	{
		Point position = Mouse.GetPosition(_saturationBrightnessCanvas);
		ApplyThumbPosition(position.X, position.Y);
	}

	private void ApplyThumbPosition(double left, double top)
	{
		if (left < 0.0)
		{
			left = 0.0;
		}
		if (top < 0.0)
		{
			top = 0.0;
		}
		if (left > _saturationBrightnessCanvas?.ActualWidth)
		{
			left = _saturationBrightnessCanvas.ActualWidth;
		}
		if (top > _saturationBrightnessCanvas?.ActualHeight)
		{
			top = _saturationBrightnessCanvas.ActualHeight;
		}
		double num = 1.0;
		Canvas? saturationBrightnessCanvas = _saturationBrightnessCanvas;
		double valueOrDefault = (num / ((saturationBrightnessCanvas != null) ? new double?(saturationBrightnessCanvas.ActualWidth / left) : ((double?)null))).GetValueOrDefault();
		double valueOrDefault2 = (1.0 - top / _saturationBrightnessCanvas?.ActualHeight).GetValueOrDefault();
		SetCurrentValue(HsbProperty, new Hsb(Hsb.Hue, valueOrDefault, valueOrDefault2));
	}

	private void SetThumbLeft()
	{
		if (_saturationBrightnessCanvas != null)
		{
			double length = _saturationBrightnessCanvas.ActualWidth / (1.0 / Hsb.Saturation);
			Canvas.SetLeft(_saturationBrightnessThumb, length);
		}
	}

	private void SetThumbTop()
	{
		if (_saturationBrightnessCanvas != null)
		{
			double length = (1.0 - Hsb.Brightness) * _saturationBrightnessCanvas.ActualHeight;
			Canvas.SetTop(_saturationBrightnessThumb, length);
		}
	}
}
