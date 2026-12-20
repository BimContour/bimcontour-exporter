using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace MaterialDesignThemes.Wpf;

[TemplatePart(Name = "PART_ClipBorder", Type = typeof(Border))]
internal class Card : ContentControl
{
	private Border? _clipBorder;

	private const double DefaultUniformCornerRadius = 4.0;

	public const string ClipBorderPartName = "PART_ClipBorder";

	public static readonly DependencyProperty UniformCornerRadiusProperty;

	private static readonly DependencyPropertyKey ContentClipPropertyKey;

	public static readonly DependencyProperty ContentClipProperty;

	public static readonly DependencyProperty ClipContentProperty;

	public double UniformCornerRadius
	{
		get
		{
			return (double)GetValue(UniformCornerRadiusProperty);
		}
		set
		{
			SetValue(UniformCornerRadiusProperty, value);
		}
	}

	public Geometry? ContentClip
	{
		get
		{
			return (Geometry)GetValue(ContentClipProperty);
		}
		private set
		{
			SetValue(ContentClipPropertyKey, value);
		}
	}

	public bool ClipContent
	{
		get
		{
			return (bool)GetValue(ClipContentProperty);
		}
		set
		{
			SetValue(ClipContentProperty, value);
		}
	}

	private static void UniformCornerRadiusChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		((Card)d).UpdateContentClip();
	}

	static Card()
	{
		UniformCornerRadiusProperty = DependencyProperty.Register("UniformCornerRadius", typeof(double), typeof(Card), new FrameworkPropertyMetadata(4.0, FrameworkPropertyMetadataOptions.AffectsMeasure, UniformCornerRadiusChangedCallback));
		ContentClipPropertyKey = DependencyProperty.RegisterReadOnly("ContentClip", typeof(Geometry), typeof(Card), new PropertyMetadata((object)null));
		ContentClipProperty = ContentClipPropertyKey.DependencyProperty;
		ClipContentProperty = DependencyProperty.Register("ClipContent", typeof(bool), typeof(Card), new PropertyMetadata(false));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(Card), new FrameworkPropertyMetadata(typeof(Card)));
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		_clipBorder = Template.FindName("PART_ClipBorder", this) as Border;
	}

	protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
	{
		base.OnRenderSizeChanged(sizeInfo);
		UpdateContentClip();
	}

	private void UpdateContentClip()
	{
		if (_clipBorder != null)
		{
			double x = Math.Max(0.0, _clipBorder.ActualWidth);
			double y = Math.Max(0.0, _clipBorder.ActualHeight);
			Rect rect = new Rect(point2: new Point(x, y), point1: new Point(0.0, 0.0));
			ContentClip = new RectangleGeometry(rect, UniformCornerRadius, UniformCornerRadius);
		}
	}
}
