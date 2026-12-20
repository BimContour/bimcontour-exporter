using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace MahApps.Metro.Controls;

[TemplatePart(Name = "PART_SaturationValueBox", Type = typeof(Control))]
[TemplatePart(Name = "PART_ColorEyeDropper", Type = typeof(ColorEyeDropper))]
internal class ColorCanvas : ColorPickerBase
{
	private FrameworkElement saturationValueBox;

	static ColorCanvas()
	{
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(ColorCanvas), new FrameworkPropertyMetadata(typeof(ColorCanvas)));
	}

	private void PART_SaturationValueBox_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		saturationValueBox.ReleaseMouseCapture();
		saturationValueBox.MouseMove -= PART_SaturationValueBox_MouseMove;
	}

	private void PART_SaturationValueBox_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		Mouse.Capture(saturationValueBox);
		saturationValueBox.MouseMove += PART_SaturationValueBox_MouseMove;
		UpdateValues(e.GetPosition(saturationValueBox));
	}

	private void PART_SaturationValueBox_MouseMove(object sender, MouseEventArgs e)
	{
		if (e.LeftButton == MouseButtonState.Pressed)
		{
			UpdateValues(e.GetPosition(saturationValueBox));
		}
	}

	private void UpdateValues(Point position)
	{
		if (!(saturationValueBox.ActualWidth < 1.0) && !(saturationValueBox.ActualHeight < 1.0))
		{
			double num = position.X / saturationValueBox.ActualWidth;
			double num2 = 1.0 - position.Y / saturationValueBox.ActualHeight;
			if (num > 1.0)
			{
				num = 1.0;
			}
			if (num2 > 1.0)
			{
				num2 = 1.0;
			}
			if (num < 0.0)
			{
				num = 0.0;
			}
			if (num2 < 0.0)
			{
				num2 = 0.0;
			}
			SetCurrentValue(ColorPickerBase.SaturationProperty, num);
			SetCurrentValue(ColorPickerBase.ValueProperty, num2);
		}
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		saturationValueBox = (FrameworkElement)GetTemplateChild("PART_SaturationValueBox");
		if (saturationValueBox != null)
		{
			saturationValueBox.MouseLeftButtonDown += PART_SaturationValueBox_MouseLeftButtonDown;
			saturationValueBox.MouseLeftButtonUp += PART_SaturationValueBox_MouseLeftButtonUp;
		}
	}
}
