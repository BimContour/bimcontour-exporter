using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using MaterialDesignThemes.Wpf.Converters;

namespace MaterialDesignThemes.Wpf;

[TypeConverter(typeof(SnackbarMessageTypeConverter))]
[TemplatePart(Name = "PART_ActionButton", Type = typeof(ButtonBase))]
internal class SnackbarMessage : ContentControl
{
	internal static readonly ResourceDictionary defaultResources;

	public const string ActionButtonPartName = "PART_ActionButton";

	private Action _templateCleanupAction = () =>
	{
	};

	public static readonly DependencyProperty ActionCommandProperty;

	public static readonly DependencyProperty ActionCommandParameterProperty;

	public static readonly DependencyProperty ActionContentProperty;

	public static readonly DependencyProperty ActionContentTemplateProperty;

	public static readonly DependencyProperty ActionContentStringFormatProperty;

	public static readonly DependencyProperty ActionContentTemplateSelectorProperty;

	public static readonly RoutedEvent ActionClickEvent;

	public static readonly DependencyProperty InlineActionButtonMaxHeightProperty;

	public static readonly DependencyProperty ContentMaxHeightProperty;

	public ICommand? ActionCommand
	{
		get
		{
			return (ICommand)GetValue(ActionCommandProperty);
		}
		set
		{
			SetValue(ActionCommandProperty, value);
		}
	}

	public object? ActionCommandParameter
	{
		get
		{
			return GetValue(ActionCommandParameterProperty);
		}
		set
		{
			SetValue(ActionCommandParameterProperty, value);
		}
	}

	public object? ActionContent
	{
		get
		{
			return GetValue(ActionContentProperty);
		}
		set
		{
			SetValue(ActionContentProperty, value);
		}
	}

	public DataTemplate? ActionContentTemplate
	{
		get
		{
			return (DataTemplate)GetValue(ActionContentTemplateProperty);
		}
		set
		{
			SetValue(ActionContentTemplateProperty, value);
		}
	}

	public string? ActionContentStringFormat
	{
		get
		{
			return (string)GetValue(ActionContentStringFormatProperty);
		}
		set
		{
			SetValue(ActionContentStringFormatProperty, value);
		}
	}

	public DataTemplateSelector? ActionContentTemplateSelector
	{
		get
		{
			return (DataTemplateSelector)GetValue(ActionContentTemplateSelectorProperty);
		}
		set
		{
			SetValue(ActionContentTemplateSelectorProperty, value);
		}
	}

	[Category("Behavior")]
	public event RoutedEventHandler ActionClick
	{
		add
		{
			AddHandler(ActionClickEvent, value);
		}
		remove
		{
			RemoveHandler(ActionClickEvent, value);
		}
	}

	static SnackbarMessage()
	{
		defaultResources = new ResourceDictionary
		{
			{
				"SecondaryHueMidBrush",
				Brushes.Transparent
			},
			{
				"MaterialDesignSnackbarRipple",
				Brushes.Transparent
			}
		};
		ActionCommandProperty = DependencyProperty.Register("ActionCommand", typeof(ICommand), typeof(SnackbarMessage), new PropertyMetadata((object)null));
		ActionCommandParameterProperty = DependencyProperty.Register("ActionCommandParameter", typeof(object), typeof(SnackbarMessage), new PropertyMetadata((object)null));
		ActionContentProperty = DependencyProperty.Register("ActionContent", typeof(object), typeof(SnackbarMessage), new PropertyMetadata((object)null));
		ActionContentTemplateProperty = DependencyProperty.Register("ActionContentTemplate", typeof(DataTemplate), typeof(SnackbarMessage), new PropertyMetadata((object)null));
		ActionContentStringFormatProperty = DependencyProperty.Register("ActionContentStringFormat", typeof(string), typeof(SnackbarMessage), new PropertyMetadata((object)null));
		ActionContentTemplateSelectorProperty = DependencyProperty.Register("ActionContentTemplateSelector", typeof(DataTemplateSelector), typeof(SnackbarMessage), new PropertyMetadata((object)null));
		ActionClickEvent = EventManager.RegisterRoutedEvent("ActionClick", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(SnackbarMessage));
		InlineActionButtonMaxHeightProperty = DependencyProperty.RegisterAttached("InlineActionButtonMaxHeight", typeof(double), typeof(SnackbarMessage), new PropertyMetadata(55.0));
		ContentMaxHeightProperty = DependencyProperty.RegisterAttached("ContentMaxHeight", typeof(double), typeof(SnackbarMessage), new PropertyMetadata(36.0));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(SnackbarMessage), new FrameworkPropertyMetadata(typeof(SnackbarMessage)));
	}

	protected virtual void OnActionClick()
	{
		RoutedEventArgs e = new RoutedEventArgs(ActionClickEvent, this);
		RaiseEvent(e);
	}

	public override void OnApplyTemplate()
	{
		_templateCleanupAction();
		ButtonBase buttonBase = GetTemplateChild("PART_ActionButton") as ButtonBase;
		if (buttonBase != null)
		{
			buttonBase.Click += ButtonBaseOnClick;
			_templateCleanupAction = () =>
			{
				buttonBase.Click -= ButtonBaseOnClick;
			};
		}
		else
		{
			_templateCleanupAction = () =>
			{
			};
		}
		base.OnApplyTemplate();
	}

	private void ButtonBaseOnClick(object sender, RoutedEventArgs routedEventArgs)
	{
		OnActionClick();
	}

	public static void SetInlineActionButtonMaxHeight(DependencyObject element, double value)
	{
		element.SetValue(InlineActionButtonMaxHeightProperty, value);
	}

	public static double GetInlineActionButtonMaxHeight(DependencyObject element)
	{
		return (double)element.GetValue(InlineActionButtonMaxHeightProperty);
	}

	public static void SetContentMaxHeight(DependencyObject element, double value)
	{
		element.SetValue(ContentMaxHeightProperty, value);
	}

	public static double GetContentMaxHeight(DependencyObject element)
	{
		return (double)element.GetValue(ContentMaxHeightProperty);
	}
}
