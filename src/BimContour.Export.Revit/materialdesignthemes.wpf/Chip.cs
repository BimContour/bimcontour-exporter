using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;

namespace MaterialDesignThemes.Wpf;

[TemplatePart(Name = "PART_DeleteButton", Type = typeof(Button))]
internal class Chip : ButtonBase
{
	public const string DeleteButtonPartName = "PART_DeleteButton";

	private ButtonBase? _deleteButton;

	public static readonly DependencyProperty IconProperty;

	public static readonly DependencyProperty IconBackgroundProperty;

	public static readonly DependencyProperty IconForegroundProperty;

	public static readonly DependencyProperty IsDeletableProperty;

	public static readonly DependencyProperty DeleteCommandProperty;

	public static readonly DependencyProperty DeleteCommandParameterProperty;

	public static readonly DependencyProperty DeleteToolTipProperty;

	public static readonly RoutedEvent DeleteClickEvent;

	public object? Icon
	{
		get
		{
			return GetValue(IconProperty);
		}
		set
		{
			SetValue(IconProperty, value);
		}
	}

	public Brush? IconBackground
	{
		get
		{
			return (Brush)GetValue(IconBackgroundProperty);
		}
		set
		{
			SetValue(IconBackgroundProperty, value);
		}
	}

	public Brush? IconForeground
	{
		get
		{
			return (Brush)GetValue(IconForegroundProperty);
		}
		set
		{
			SetValue(IconForegroundProperty, value);
		}
	}

	public bool IsDeletable
	{
		get
		{
			return (bool)GetValue(IsDeletableProperty);
		}
		set
		{
			SetValue(IsDeletableProperty, value);
		}
	}

	public ICommand? DeleteCommand
	{
		get
		{
			return (ICommand)GetValue(DeleteCommandProperty);
		}
		set
		{
			SetValue(DeleteCommandProperty, value);
		}
	}

	public object? DeleteCommandParameter
	{
		get
		{
			return GetValue(DeleteCommandParameterProperty);
		}
		set
		{
			SetValue(DeleteCommandParameterProperty, value);
		}
	}

	public object? DeleteToolTip
	{
		get
		{
			return GetValue(DeleteToolTipProperty);
		}
		set
		{
			SetValue(DeleteToolTipProperty, value);
		}
	}

	[Category("Behavior")]
	public event RoutedEventHandler DeleteClick
	{
		add
		{
			AddHandler(DeleteClickEvent, value);
		}
		remove
		{
			RemoveHandler(DeleteClickEvent, value);
		}
	}

	static Chip()
	{
		IconProperty = DependencyProperty.Register("Icon", typeof(object), typeof(Chip), new PropertyMetadata((object)null));
		IconBackgroundProperty = DependencyProperty.Register("IconBackground", typeof(Brush), typeof(Chip), new PropertyMetadata((object)null));
		IconForegroundProperty = DependencyProperty.Register("IconForeground", typeof(Brush), typeof(Chip), new PropertyMetadata((object)null));
		IsDeletableProperty = DependencyProperty.Register("IsDeletable", typeof(bool), typeof(Chip), new PropertyMetadata(false));
		DeleteCommandProperty = DependencyProperty.Register("DeleteCommand", typeof(ICommand), typeof(Chip), new PropertyMetadata((object)null));
		DeleteCommandParameterProperty = DependencyProperty.Register("DeleteCommandParameter", typeof(object), typeof(Chip), new PropertyMetadata((object)null));
		DeleteToolTipProperty = DependencyProperty.Register("DeleteToolTip", typeof(object), typeof(Chip), new PropertyMetadata((object)null));
		DeleteClickEvent = EventManager.RegisterRoutedEvent("DeleteClick", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(Chip));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(Chip), new FrameworkPropertyMetadata(typeof(Chip)));
	}

	public override void OnApplyTemplate()
	{
		if (_deleteButton != null)
		{
			_deleteButton.Click -= DeleteButtonOnClick;
		}
		_deleteButton = GetTemplateChild("PART_DeleteButton") as ButtonBase;
		if (_deleteButton != null)
		{
			_deleteButton.Click += DeleteButtonOnClick;
		}
		base.OnApplyTemplate();
	}

	protected virtual void OnDeleteClick()
	{
		RaiseEvent(new RoutedEventArgs(DeleteClickEvent, this));
		ICommand? deleteCommand = DeleteCommand;
		if (deleteCommand != null && deleteCommand.CanExecute(DeleteCommandParameter))
		{
			DeleteCommand.Execute(DeleteCommandParameter);
		}
	}

	private void DeleteButtonOnClick(object sender, RoutedEventArgs routedEventArgs)
	{
		OnDeleteClick();
		routedEventArgs.Handled = true;
	}
}
