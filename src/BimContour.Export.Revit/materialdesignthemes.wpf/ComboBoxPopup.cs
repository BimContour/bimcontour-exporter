using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;

namespace MaterialDesignThemes.Wpf;

internal class ComboBoxPopup : Popup
{
	private struct PositioningData
	{
		public Visual MainVisual { get; }

		public double OffsetX { get; }

		public double NewUpY { get; }

		public double NewDownY { get; }

		public double PopupLocationX => LocationX + OffsetX;

		public Size PopupSize { get; }

		public Size TargetSize { get; }

		public double LocationX { get; }

		public double LocationY { get; }

		public double ScreenHeight { get; }

		public double ScreenWidth { get; }

		public PositioningData(Visual mainVisual, double offsetX, double newUpY, double newDownY, Size popupSize, Size targetSize, double locationX, double locationY, double screenHeight, double screenWidth)
		{
			MainVisual = mainVisual;
			OffsetX = Round(offsetX);
			NewUpY = Round(newUpY);
			NewDownY = Round(newDownY);
			PopupSize = popupSize;
			TargetSize = targetSize;
			LocationX = locationX;
			LocationY = locationY;
			ScreenWidth = screenWidth;
			ScreenHeight = screenHeight;
		}
	}

	public static readonly DependencyProperty ClassicContentTemplateProperty = DependencyProperty.Register("ClassicContentTemplate", typeof(ControlTemplate), typeof(ComboBoxPopup), new PropertyMetadata(null));

	public static readonly DependencyProperty UpVerticalOffsetProperty = DependencyProperty.Register("UpVerticalOffset", typeof(double), typeof(ComboBoxPopup), new PropertyMetadata(0.0));

	public static readonly DependencyProperty DownVerticalOffsetProperty = DependencyProperty.Register("DownVerticalOffset", typeof(double), typeof(ComboBoxPopup), new PropertyMetadata(0.0));

	private static readonly DependencyProperty BackgroundProperty = DependencyProperty.Register("Background", typeof(Brush), typeof(ComboBoxPopup), new PropertyMetadata((object)null));

	public static readonly DependencyProperty DefaultVerticalOffsetProperty = DependencyProperty.Register("DefaultVerticalOffset", typeof(double), typeof(ComboBoxPopup), new PropertyMetadata(0.0));

	public static readonly DependencyProperty VisiblePlacementWidthProperty = DependencyProperty.Register("VisiblePlacementWidth", typeof(double), typeof(ComboBoxPopup), new PropertyMetadata(0.0));

	public static readonly DependencyProperty CornerRadiusProperty = DependencyProperty.Register("CornerRadius", typeof(CornerRadius), typeof(ComboBoxPopup), new FrameworkPropertyMetadata(default(CornerRadius)));

	public static readonly DependencyProperty ContentMarginProperty = DependencyProperty.Register("ContentMargin", typeof(Thickness), typeof(ComboBoxPopup), new FrameworkPropertyMetadata(default(Thickness)));

	public static readonly DependencyProperty ContentMinWidthProperty = DependencyProperty.Register("ContentMinWidth", typeof(double), typeof(ComboBoxPopup), new FrameworkPropertyMetadata(0.0));

	public static readonly DependencyProperty RelativeHorizontalOffsetProperty = DependencyProperty.Register("RelativeHorizontalOffset", typeof(double), typeof(ComboBoxPopup), new FrameworkPropertyMetadata(0.0));

	public static readonly DependencyProperty OpenDirectionProperty = DependencyProperty.Register("OpenDirection", typeof(PopupDirection), typeof(ComboBoxPopup), new PropertyMetadata(PopupDirection.None));

	public static readonly DependencyProperty CustomPopupPlacementCallbackOverrideProperty = DependencyProperty.Register("CustomPopupPlacementCallbackOverride", typeof(CustomPopupPlacementCallback), typeof(ComboBoxPopup), new PropertyMetadata((object)null));

	public ControlTemplate? ClassicContentTemplate
	{
		get
		{
			return (ControlTemplate)GetValue(ClassicContentTemplateProperty);
		}
		set
		{
			SetValue(ClassicContentTemplateProperty, value);
		}
	}

	public double UpVerticalOffset
	{
		get
		{
			return (double)GetValue(UpVerticalOffsetProperty);
		}
		set
		{
			SetValue(UpVerticalOffsetProperty, value);
		}
	}

	public double DownVerticalOffset
	{
		get
		{
			return (double)GetValue(DownVerticalOffsetProperty);
		}
		set
		{
			SetValue(DownVerticalOffsetProperty, value);
		}
	}

	public Brush? Background
	{
		get
		{
			return (Brush)GetValue(BackgroundProperty);
		}
		set
		{
			SetValue(BackgroundProperty, value);
		}
	}

	public double DefaultVerticalOffset
	{
		get
		{
			return (double)GetValue(DefaultVerticalOffsetProperty);
		}
		set
		{
			SetValue(DefaultVerticalOffsetProperty, value);
		}
	}

	public double VisiblePlacementWidth
	{
		get
		{
			return (double)GetValue(VisiblePlacementWidthProperty);
		}
		set
		{
			SetValue(VisiblePlacementWidthProperty, value);
		}
	}

	public CornerRadius CornerRadius
	{
		get
		{
			return (CornerRadius)GetValue(CornerRadiusProperty);
		}
		set
		{
			SetValue(CornerRadiusProperty, value);
		}
	}

	public Thickness ContentMargin
	{
		get
		{
			return (Thickness)GetValue(ContentMarginProperty);
		}
		set
		{
			SetValue(ContentMarginProperty, value);
		}
	}

	public double ContentMinWidth
	{
		get
		{
			return (double)GetValue(ContentMinWidthProperty);
		}
		set
		{
			SetValue(ContentMinWidthProperty, value);
		}
	}

	public double RelativeHorizontalOffset
	{
		get
		{
			return (double)GetValue(RelativeHorizontalOffsetProperty);
		}
		set
		{
			SetValue(RelativeHorizontalOffsetProperty, value);
		}
	}

	public PopupDirection OpenDirection
	{
		get
		{
			return (PopupDirection)GetValue(OpenDirectionProperty);
		}
		set
		{
			SetValue(OpenDirectionProperty, value);
		}
	}

	public CustomPopupPlacementCallback? CustomPopupPlacementCallbackOverride
	{
		get
		{
			return (CustomPopupPlacementCallback)GetValue(CustomPopupPlacementCallbackOverrideProperty);
		}
		set
		{
			SetValue(CustomPopupPlacementCallbackOverrideProperty, value);
		}
	}

	public ComboBoxPopup()
	{
		CustomPopupPlacementCallback = ComboBoxCustomPopupPlacementCallback;
	}

	protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
	{
		base.OnPropertyChanged(e);
		if (e.Property == Popup.ChildProperty && Child is ContentControl contentControl && contentControl.Template != ClassicContentTemplate)
		{
			contentControl.Template = ClassicContentTemplate;
		}
	}

	protected override void OnClosed(EventArgs e)
	{
		SetCurrentValue(OpenDirectionProperty, PopupDirection.None);
		base.OnClosed(e);
	}

	private CustomPopupPlacement[] ComboBoxCustomPopupPlacementCallback(Size popupSize, Size targetSize, Point offset)
	{
		if (CustomPopupPlacementCallbackOverride != null)
		{
			return CustomPopupPlacementCallbackOverride(popupSize, targetSize, offset);
		}
		List<DependencyObject> list = PlacementTarget.GetVisualAncestry().ToList();
		Panel parent = list.OfType<Panel>().First();
		VisiblePlacementWidth = TreeHelper.GetVisibleWidth((FrameworkElement)PlacementTarget, parent, FlowDirection);
		PositioningData positioningData = GetPositioningData(list, popupSize, targetSize);
		double num = DpiHelper.TransformToDeviceY(positioningData.MainVisual, DefaultVerticalOffset);
		double y;
		PopupDirection popupDirection;
		if (positioningData.LocationY + positioningData.PopupSize.Height > positioningData.ScreenHeight)
		{
			y = 0.0 - (num + positioningData.PopupSize.Height);
			popupDirection = PopupDirection.Up;
		}
		else
		{
			y = num + positioningData.TargetSize.Height;
			popupDirection = PopupDirection.Down;
		}
		SetCurrentValue(OpenDirectionProperty, popupDirection);
		return new CustomPopupPlacement[1]
		{
			new CustomPopupPlacement(new Point(positioningData.OffsetX, y), PopupPrimaryAxis.Horizontal)
		};
		PositioningData GetPositioningData(IEnumerable<DependencyObject?> visualAncestry, Size popupSize2, Size targetSize2)
		{
			Point point = PlacementTarget.PointToScreen(new Point(0.0, 0.0));
			Visual visual = visualAncestry.OfType<Visual>().LastOrDefault() ?? throw new ArgumentException("visualAncestry must contains at least one Visual control inside.");
			Visual visual2 = visualAncestry.OfType<Visual>().FirstOrDefault() ?? throw new ArgumentException("visualAncestry must contains at least one Visual control inside.");
			Screen screen = Screen.FromPoint(point);
			int num2 = (int)screen.Bounds.Width;
			int num3 = (int)screen.Bounds.Height;
			int num4 = (int)(point.X - screen.Bounds.X) % num2;
			int num5 = (int)(point.Y - screen.Bounds.Y) % num3;
			double newUpY = DpiHelper.TransformToDeviceY(visual, UpVerticalOffset) * ScaleHelper.GetTotalTransformScaleY(visual2) - popupSize2.Height + targetSize2.Height;
			double newDownY = DpiHelper.TransformToDeviceY(visual, DownVerticalOffset) * ScaleHelper.GetTotalTransformScaleY(visual2);
			double num6 = DpiHelper.TransformToDeviceX(visual, RelativeHorizontalOffset) * ScaleHelper.GetTotalTransformScaleX(visual2);
			num6 = ((FlowDirection == FlowDirection.LeftToRight) ? Round(num6) : Math.Truncate(num6 - targetSize2.Width));
			return new PositioningData(visual, num6, newUpY, newDownY, popupSize2, targetSize2, num4, num5, num3, num2);
		}
	}

	private static double Round(double val)
	{
		return (val < 0.0) ? ((int)(val - 0.5)) : ((int)(val + 0.5));
	}
}
