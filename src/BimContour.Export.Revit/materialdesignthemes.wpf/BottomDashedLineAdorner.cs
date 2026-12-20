using System.Windows;
using System.Windows.Documents;
using System.Windows.Media;

namespace MaterialDesignThemes.Wpf;

internal class BottomDashedLineAdorner : Adorner
{
	private static readonly Thickness DefaultThickness = new Thickness(1.0);

	private const double DefaultThicknessScale = 1.33;

	private const double DefaultOpacity = 0.56;

	public static readonly DependencyProperty IsAttachedProperty = DependencyProperty.RegisterAttached("IsAttached", typeof(bool), typeof(BottomDashedLineAdorner), new PropertyMetadata(false, OnIsAttachedChanged));

	public static readonly DependencyProperty BrushProperty = DependencyProperty.RegisterAttached("Brush", typeof(Brush), typeof(BottomDashedLineAdorner), new PropertyMetadata((object)null));

	public static readonly DependencyProperty ThicknessProperty = DependencyProperty.RegisterAttached("Thickness", typeof(Thickness), typeof(BottomDashedLineAdorner), new PropertyMetadata(DefaultThickness));

	public static readonly DependencyProperty ThicknessScaleProperty = DependencyProperty.RegisterAttached("ThicknessScale", typeof(double), typeof(BottomDashedLineAdorner), new PropertyMetadata(1.33));

	public static readonly DependencyProperty BrushOpacityProperty = DependencyProperty.RegisterAttached("BrushOpacity", typeof(double), typeof(BottomDashedLineAdorner), new PropertyMetadata(0.56));

	public static bool GetIsAttached(DependencyObject element)
	{
		return (bool)element.GetValue(IsAttachedProperty);
	}

	public static void SetIsAttached(DependencyObject element, bool value)
	{
		element.SetValue(IsAttachedProperty, value);
	}

	public static Brush? GetBrush(DependencyObject element)
	{
		return (Brush)element.GetValue(BrushProperty);
	}

	public static void SetBrush(DependencyObject element, Brush? value)
	{
		element.SetValue(BrushProperty, value);
	}

	public static Thickness GetThickness(DependencyObject element)
	{
		return (Thickness)element.GetValue(ThicknessProperty);
	}

	public static void SetThickness(DependencyObject element, Thickness value)
	{
		element.SetValue(ThicknessProperty, value);
	}

	public static double GetThicknessScale(DependencyObject element)
	{
		return (double)element.GetValue(ThicknessScaleProperty);
	}

	public static void SetThicknessScale(DependencyObject element, double value)
	{
		element.SetValue(ThicknessScaleProperty, value);
	}

	public static double GetBrushOpacity(DependencyObject element)
	{
		return (double)element.GetValue(BrushOpacityProperty);
	}

	public static void SetBrushOpacity(DependencyObject element, double value)
	{
		element.SetValue(BrushOpacityProperty, value);
	}

	public BottomDashedLineAdorner(UIElement adornedElement)
		: base(adornedElement)
	{
	}

	protected override void OnRender(DrawingContext drawingContext)
	{
		Rect rect = new Rect(AdornedElement.RenderSize);
		double thickness = GetThickness(AdornedElement).Bottom * GetThicknessScale(AdornedElement);
		double brushOpacity = GetBrushOpacity(AdornedElement);
		Pen pen = new Pen(GetBrush(AdornedElement), thickness)
		{
			DashStyle = DashStyles.Dash,
			DashCap = PenLineCap.Round
		};
		drawingContext.PushOpacity(brushOpacity);
		drawingContext.DrawLine(pen, rect.BottomLeft, rect.BottomRight);
		drawingContext.Pop();
	}

	private static void OnIsAttachedChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		UIElement uIElement = (UIElement)d;
		if ((bool)e.NewValue)
		{
			uIElement.AddAdorner(new BottomDashedLineAdorner(uIElement));
		}
		else
		{
			uIElement.RemoveAdorners<BottomDashedLineAdorner>();
		}
	}
}
