using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace MaterialDesignThemes.Wpf;

[TemplateVisualState(GroupName = "FlipStates", Name = "Flipped")]
[TemplateVisualState(GroupName = "FlipStates", Name = "Unflipped")]
internal class Flipper : Control
{
	public static readonly RoutedCommand FlipCommand;

	public const string TemplateFlipGroupName = "FlipStates";

	public const string TemplateFlippedStateName = "Flipped";

	public const string TemplateUnflippedStateName = "Unflipped";

	public static readonly DependencyProperty FrontContentProperty;

	public static readonly DependencyProperty FrontContentTemplateProperty;

	public static readonly DependencyProperty FrontContentTemplateSelectorProperty;

	public static readonly DependencyProperty FrontContentStringFormatProperty;

	public static readonly DependencyProperty BackContentProperty;

	public static readonly DependencyProperty BackContentTemplateProperty;

	public static readonly DependencyProperty BackContentTemplateSelectorProperty;

	public static readonly DependencyProperty BackContentStringFormatProperty;

	public static readonly DependencyProperty IsFlippedProperty;

	public static readonly RoutedEvent IsFlippedChangedEvent;

	public object? FrontContent
	{
		get
		{
			return GetValue(FrontContentProperty);
		}
		set
		{
			SetValue(FrontContentProperty, value);
		}
	}

	public DataTemplate? FrontContentTemplate
	{
		get
		{
			return (DataTemplate)GetValue(FrontContentTemplateProperty);
		}
		set
		{
			SetValue(FrontContentTemplateProperty, value);
		}
	}

	public DataTemplateSelector? FrontContentTemplateSelector
	{
		get
		{
			return (DataTemplateSelector)GetValue(FrontContentTemplateSelectorProperty);
		}
		set
		{
			SetValue(FrontContentTemplateSelectorProperty, value);
		}
	}

	public string? FrontContentStringFormat
	{
		get
		{
			return (string)GetValue(FrontContentStringFormatProperty);
		}
		set
		{
			SetValue(FrontContentStringFormatProperty, value);
		}
	}

	public object? BackContent
	{
		get
		{
			return GetValue(BackContentProperty);
		}
		set
		{
			SetValue(BackContentProperty, value);
		}
	}

	public DataTemplate? BackContentTemplate
	{
		get
		{
			return (DataTemplate)GetValue(BackContentTemplateProperty);
		}
		set
		{
			SetValue(BackContentTemplateProperty, value);
		}
	}

	public DataTemplateSelector? BackContentTemplateSelector
	{
		get
		{
			return (DataTemplateSelector)GetValue(BackContentTemplateSelectorProperty);
		}
		set
		{
			SetValue(BackContentTemplateSelectorProperty, value);
		}
	}

	public string? BackContentStringFormat
	{
		get
		{
			return (string)GetValue(BackContentStringFormatProperty);
		}
		set
		{
			SetValue(BackContentStringFormatProperty, value);
		}
	}

	public bool IsFlipped
	{
		get
		{
			return (bool)GetValue(IsFlippedProperty);
		}
		set
		{
			SetValue(IsFlippedProperty, value);
		}
	}

	public event RoutedPropertyChangedEventHandler<bool> IsFlippedChanged
	{
		add
		{
			AddHandler(IsFlippedChangedEvent, value);
		}
		remove
		{
			RemoveHandler(IsFlippedChangedEvent, value);
		}
	}

	static Flipper()
	{
		FlipCommand = new RoutedCommand();
		FrontContentProperty = DependencyProperty.Register("FrontContent", typeof(object), typeof(Flipper), new PropertyMetadata((object)null));
		FrontContentTemplateProperty = DependencyProperty.Register("FrontContentTemplate", typeof(DataTemplate), typeof(Flipper), new PropertyMetadata((object)null));
		FrontContentTemplateSelectorProperty = DependencyProperty.Register("FrontContentTemplateSelector", typeof(DataTemplateSelector), typeof(Flipper), new PropertyMetadata((object)null));
		FrontContentStringFormatProperty = DependencyProperty.Register("FrontContentStringFormat", typeof(string), typeof(Flipper), new PropertyMetadata((object)null));
		BackContentProperty = DependencyProperty.Register("BackContent", typeof(object), typeof(Flipper), new PropertyMetadata((object)null));
		BackContentTemplateProperty = DependencyProperty.Register("BackContentTemplate", typeof(DataTemplate), typeof(Flipper), new PropertyMetadata((object)null));
		BackContentTemplateSelectorProperty = DependencyProperty.Register("BackContentTemplateSelector", typeof(DataTemplateSelector), typeof(Flipper), new PropertyMetadata((object)null));
		BackContentStringFormatProperty = DependencyProperty.Register("BackContentStringFormat", typeof(string), typeof(Flipper), new PropertyMetadata((object)null));
		IsFlippedProperty = DependencyProperty.Register("IsFlipped", typeof(bool), typeof(Flipper), new PropertyMetadata(false, IsFlippedPropertyChangedCallback));
		IsFlippedChangedEvent = EventManager.RegisterRoutedEvent("IsFlipped", RoutingStrategy.Bubble, typeof(RoutedPropertyChangedEventHandler<bool>), typeof(Flipper));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(Flipper), new FrameworkPropertyMetadata(typeof(Flipper)));
	}

	public Flipper()
	{
		CommandBindings.Add(new CommandBinding(FlipCommand, FlipHandler));
	}

	private static void IsFlippedPropertyChangedCallback(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs)
	{
		Flipper flipper = (Flipper)dependencyObject;
		flipper.UpdateVisualStates(useTransitions: true);
		OnIsFlippedChanged(flipper, dependencyPropertyChangedEventArgs);
	}

	private static void OnIsFlippedChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		Flipper flipper = (Flipper)d;
		RoutedPropertyChangedEventArgs<bool> e2 = new RoutedPropertyChangedEventArgs<bool>((bool)e.OldValue, (bool)e.NewValue)
		{
			RoutedEvent = IsFlippedChangedEvent
		};
		flipper.RaiseEvent(e2);
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		UpdateVisualStates(useTransitions: false);
	}

	private void UpdateVisualStates(bool useTransitions)
	{
		VisualStateManager.GoToState(this, IsFlipped ? "Flipped" : "Unflipped", useTransitions);
	}

	private void FlipHandler(object sender, ExecutedRoutedEventArgs executedRoutedEventArgs)
	{
		SetCurrentValue(IsFlippedProperty, !IsFlipped);
	}
}
