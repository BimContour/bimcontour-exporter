using System.Windows;
using System.Windows.Controls;

namespace MaterialDesignThemes.Wpf;

[TemplatePart(Name = "PART_PopupBox", Type = typeof(PopupBox))]
[TemplatePart(Name = "PART_RightButton", Type = typeof(Button))]
internal class SplitButton : Button
{
	public const string PopupBoxPartName = "PART_PopupBox";

	public const string RightButtonPartName = "PART_RightButton";

	public static readonly DependencyProperty PopupPlacementModeProperty;

	public static readonly DependencyProperty PopupElevationProperty;

	public static readonly DependencyProperty PopupUniformCornerRadiusProperty;

	public static readonly DependencyProperty PopupContentProperty;

	public static readonly DependencyProperty PopupContentStringFormatProperty;

	public static readonly DependencyProperty PopupContentTemplateProperty;

	public static readonly DependencyProperty PopupContentTemplateSelectorProperty;

	public static readonly DependencyProperty SplitContentProperty;

	public static readonly DependencyProperty SplitContentStringFormatProperty;

	public static readonly DependencyProperty SplitContentTemplateProperty;

	public static readonly DependencyProperty SplitContentTemplateSelectorProperty;

	public static readonly DependencyProperty ButtonStyleProperty;

	private PopupBox? _popupBox;

	private Button? _rightButton;

	public PopupBoxPlacementMode PopupPlacementMode
	{
		get
		{
			return (PopupBoxPlacementMode)GetValue(PopupPlacementModeProperty);
		}
		set
		{
			SetValue(PopupPlacementModeProperty, value);
		}
	}

	public Elevation PopupElevation
	{
		get
		{
			return (Elevation)GetValue(PopupElevationProperty);
		}
		set
		{
			SetValue(PopupElevationProperty, value);
		}
	}

	public double PopupUniformCornerRadius
	{
		get
		{
			return (double)GetValue(PopupUniformCornerRadiusProperty);
		}
		set
		{
			SetValue(PopupUniformCornerRadiusProperty, value);
		}
	}

	public object PopupContent
	{
		get
		{
			return GetValue(PopupContentProperty);
		}
		set
		{
			SetValue(PopupContentProperty, value);
		}
	}

	public string PopupContentStringFormat
	{
		get
		{
			return (string)GetValue(PopupContentStringFormatProperty);
		}
		set
		{
			SetValue(PopupContentStringFormatProperty, value);
		}
	}

	public DataTemplate PopupContentTemplate
	{
		get
		{
			return (DataTemplate)GetValue(PopupContentTemplateProperty);
		}
		set
		{
			SetValue(PopupContentTemplateProperty, value);
		}
	}

	public DataTemplateSelector PopupContentTemplateSelector
	{
		get
		{
			return (DataTemplateSelector)GetValue(PopupContentTemplateSelectorProperty);
		}
		set
		{
			SetValue(PopupContentTemplateSelectorProperty, value);
		}
	}

	public object SplitContent
	{
		get
		{
			return GetValue(SplitContentProperty);
		}
		set
		{
			SetValue(SplitContentProperty, value);
		}
	}

	public string SplitContentStringFormat
	{
		get
		{
			return (string)GetValue(SplitContentStringFormatProperty);
		}
		set
		{
			SetValue(SplitContentStringFormatProperty, value);
		}
	}

	public DataTemplate SplitContentTemplate
	{
		get
		{
			return (DataTemplate)GetValue(SplitContentTemplateProperty);
		}
		set
		{
			SetValue(SplitContentTemplateProperty, value);
		}
	}

	public DataTemplateSelector SplitContentTemplateSelector
	{
		get
		{
			return (DataTemplateSelector)GetValue(SplitContentTemplateSelectorProperty);
		}
		set
		{
			SetValue(SplitContentTemplateSelectorProperty, value);
		}
	}

	public Style ButtonStyle
	{
		get
		{
			return (Style)GetValue(ButtonStyleProperty);
		}
		set
		{
			SetValue(ButtonStyleProperty, value);
		}
	}

	static SplitButton()
	{
		PopupPlacementModeProperty = DependencyProperty.Register("PopupPlacementMode", typeof(PopupBoxPlacementMode), typeof(SplitButton), new PropertyMetadata(PopupBoxPlacementMode.BottomAndAlignLeftEdges));
		PopupElevationProperty = DependencyProperty.Register("PopupElevation", typeof(Elevation), typeof(SplitButton), new PropertyMetadata(Elevation.Dp0));
		PopupUniformCornerRadiusProperty = DependencyProperty.Register("PopupUniformCornerRadius", typeof(double), typeof(SplitButton), new PropertyMetadata(0.0));
		PopupContentProperty = DependencyProperty.Register("PopupContent", typeof(object), typeof(SplitButton), new PropertyMetadata((object)null));
		PopupContentStringFormatProperty = DependencyProperty.Register("PopupContentStringFormat", typeof(string), typeof(SplitButton), new PropertyMetadata((object)null));
		PopupContentTemplateProperty = DependencyProperty.Register("PopupContentTemplate", typeof(DataTemplate), typeof(SplitButton), new PropertyMetadata((object)null));
		PopupContentTemplateSelectorProperty = DependencyProperty.Register("PopupContentTemplateSelector", typeof(DataTemplateSelector), typeof(SplitButton), new PropertyMetadata((object)null));
		SplitContentProperty = DependencyProperty.Register("SplitContent", typeof(object), typeof(SplitButton), new PropertyMetadata((object)null));
		SplitContentStringFormatProperty = DependencyProperty.Register("SplitContentStringFormat", typeof(string), typeof(SplitButton), new PropertyMetadata((object)null));
		SplitContentTemplateProperty = DependencyProperty.Register("SplitContentTemplate", typeof(DataTemplate), typeof(SplitButton), new PropertyMetadata((object)null));
		SplitContentTemplateSelectorProperty = DependencyProperty.Register("SplitContentTemplateSelector", typeof(DataTemplateSelector), typeof(SplitButton), new PropertyMetadata((object)null));
		ButtonStyleProperty = DependencyProperty.Register("ButtonStyle", typeof(Style), typeof(SplitButton), new PropertyMetadata((object)null));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(SplitButton), new FrameworkPropertyMetadata(typeof(SplitButton)));
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		_popupBox = GetTemplateChild("PART_PopupBox") as PopupBox;
		_rightButton = GetTemplateChild("PART_RightButton") as Button;
		if (_rightButton != null)
		{
			WeakEventManager<Button, RoutedEventArgs>.RemoveHandler(_rightButton, "Click", OpenPopupBox);
			WeakEventManager<Button, RoutedEventArgs>.AddHandler(_rightButton, "Click", OpenPopupBox);
		}
		void OpenPopupBox(object? sender, RoutedEventArgs e)
		{
			if (_popupBox != null)
			{
				_popupBox.IsPopupOpen = true;
				e.Handled = true;
			}
		}
	}
}
