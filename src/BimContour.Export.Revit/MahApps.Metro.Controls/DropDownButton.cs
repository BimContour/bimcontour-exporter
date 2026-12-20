using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using MahApps.Metro.ValueBoxes;

namespace MahApps.Metro.Controls;

[ContentProperty("ItemsSource")]
[TemplatePart(Name = "PART_Button", Type = typeof(Button))]
[TemplatePart(Name = "PART_ButtonContent", Type = typeof(ContentControl))]
[TemplatePart(Name = "PART_Menu", Type = typeof(ContextMenu))]
[StyleTypedProperty(Property = "ButtonStyle", StyleTargetType = typeof(Button))]
[StyleTypedProperty(Property = "MenuStyle", StyleTargetType = typeof(ContextMenu))]
internal class DropDownButton : ItemsControl, ICommandSource
{
	public static readonly RoutedEvent ClickEvent;

	public static readonly DependencyProperty IsExpandedProperty;

	public static readonly DependencyProperty ExtraTagProperty;

	public static readonly DependencyProperty OrientationProperty;

	public static readonly DependencyProperty IconProperty;

	public static readonly DependencyProperty IconTemplateProperty;

	public static readonly DependencyProperty CommandProperty;

	public static readonly DependencyProperty CommandTargetProperty;

	public static readonly DependencyProperty CommandParameterProperty;

	public static readonly DependencyProperty ContentProperty;

	public static readonly DependencyProperty ContentTemplateProperty;

	public static readonly DependencyProperty ContentTemplateSelectorProperty;

	public static readonly DependencyProperty ContentStringFormatProperty;

	public static readonly DependencyProperty ButtonStyleProperty;

	public static readonly DependencyProperty MenuStyleProperty;

	public static readonly DependencyProperty ArrowBrushProperty;

	public static readonly DependencyProperty ArrowMouseOverBrushProperty;

	public static readonly DependencyProperty ArrowPressedBrushProperty;

	public static readonly DependencyProperty ArrowVisibilityProperty;

	private bool canExecute = true;

	private Button button;

	private ContextMenu contextMenu;

	public bool IsExpanded
	{
		get
		{
			return (bool)GetValue(IsExpandedProperty);
		}
		set
		{
			SetValue(IsExpandedProperty, BooleanBoxes.Box(value));
		}
	}

	public object ExtraTag
	{
		get
		{
			return GetValue(ExtraTagProperty);
		}
		set
		{
			SetValue(ExtraTagProperty, value);
		}
	}

	public Orientation Orientation
	{
		get
		{
			return (Orientation)GetValue(OrientationProperty);
		}
		set
		{
			SetValue(OrientationProperty, value);
		}
	}

	[Bindable(true)]
	public object Icon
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

	[Bindable(true)]
	public DataTemplate IconTemplate
	{
		get
		{
			return (DataTemplate)GetValue(IconTemplateProperty);
		}
		set
		{
			SetValue(IconTemplateProperty, value);
		}
	}

	public ICommand Command
	{
		get
		{
			return (ICommand)GetValue(CommandProperty);
		}
		set
		{
			SetValue(CommandProperty, value);
		}
	}

	public IInputElement CommandTarget
	{
		get
		{
			return (IInputElement)GetValue(CommandTargetProperty);
		}
		set
		{
			SetValue(CommandTargetProperty, value);
		}
	}

	public object CommandParameter
	{
		get
		{
			return GetValue(CommandParameterProperty);
		}
		set
		{
			SetValue(CommandParameterProperty, value);
		}
	}

	public object Content
	{
		get
		{
			return GetValue(ContentProperty);
		}
		set
		{
			SetValue(ContentProperty, value);
		}
	}

	[Bindable(true)]
	public DataTemplate ContentTemplate
	{
		get
		{
			return (DataTemplate)GetValue(ContentTemplateProperty);
		}
		set
		{
			SetValue(ContentTemplateProperty, value);
		}
	}

	[Bindable(true)]
	public DataTemplateSelector ContentTemplateSelector
	{
		get
		{
			return (DataTemplateSelector)GetValue(ContentTemplateSelectorProperty);
		}
		set
		{
			SetValue(ContentTemplateSelectorProperty, value);
		}
	}

	[Bindable(true)]
	public string ContentStringFormat
	{
		get
		{
			return (string)GetValue(ContentStringFormatProperty);
		}
		set
		{
			SetValue(ContentStringFormatProperty, value);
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

	public Style MenuStyle
	{
		get
		{
			return (Style)GetValue(MenuStyleProperty);
		}
		set
		{
			SetValue(MenuStyleProperty, value);
		}
	}

	public Brush ArrowBrush
	{
		get
		{
			return (Brush)GetValue(ArrowBrushProperty);
		}
		set
		{
			SetValue(ArrowBrushProperty, value);
		}
	}

	public Brush ArrowMouseOverBrush
	{
		get
		{
			return (Brush)GetValue(ArrowMouseOverBrushProperty);
		}
		set
		{
			SetValue(ArrowMouseOverBrushProperty, value);
		}
	}

	public Brush ArrowPressedBrush
	{
		get
		{
			return (Brush)GetValue(ArrowPressedBrushProperty);
		}
		set
		{
			SetValue(ArrowPressedBrushProperty, value);
		}
	}

	public Visibility ArrowVisibility
	{
		get
		{
			return (Visibility)GetValue(ArrowVisibilityProperty);
		}
		set
		{
			SetValue(ArrowVisibilityProperty, value);
		}
	}

	protected override bool IsEnabledCore
	{
		get
		{
			if (base.IsEnabledCore)
			{
				return CanExecute;
			}
			return false;
		}
	}

	private bool CanExecute
	{
		get
		{
			return canExecute;
		}
		set
		{
			if (value != canExecute)
			{
				canExecute = value;
				CoerceValue(UIElement.IsEnabledProperty);
			}
		}
	}

	public event RoutedEventHandler Click
	{
		add
		{
			AddHandler(ClickEvent, value);
		}
		remove
		{
			RemoveHandler(ClickEvent, value);
		}
	}

	private static void OnIsExpandedPropertyChangedCallback(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs)
	{
		if (dependencyObject is DropDownButton dropDownButton)
		{
			dropDownButton.SetContextMenuPlacementTarget(dropDownButton.contextMenu);
		}
	}

	protected virtual void SetContextMenuPlacementTarget(ContextMenu contextMenu)
	{
		if (button != null)
		{
			contextMenu.PlacementTarget = button;
		}
	}

	private static void OnCommandPropertyChangedCallback(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
	{
		(dependencyObject as DropDownButton)?.OnCommandChanged((ICommand)e.OldValue, (ICommand)e.NewValue);
	}

	static DropDownButton()
	{
		ClickEvent = EventManager.RegisterRoutedEvent("Click", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(DropDownButton));
		IsExpandedProperty = DependencyProperty.Register("IsExpanded", typeof(bool), typeof(DropDownButton), new FrameworkPropertyMetadata(BooleanBoxes.FalseBox, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnIsExpandedPropertyChangedCallback));
		ExtraTagProperty = DependencyProperty.Register("ExtraTag", typeof(object), typeof(DropDownButton));
		OrientationProperty = DependencyProperty.Register("Orientation", typeof(Orientation), typeof(DropDownButton), new FrameworkPropertyMetadata(Orientation.Horizontal, FrameworkPropertyMetadataOptions.AffectsMeasure));
		IconProperty = DependencyProperty.Register("Icon", typeof(object), typeof(DropDownButton));
		IconTemplateProperty = DependencyProperty.Register("IconTemplate", typeof(DataTemplate), typeof(DropDownButton));
		CommandProperty = DependencyProperty.Register("Command", typeof(ICommand), typeof(DropDownButton), new PropertyMetadata(null, OnCommandPropertyChangedCallback));
		CommandTargetProperty = DependencyProperty.Register("CommandTarget", typeof(IInputElement), typeof(DropDownButton), new PropertyMetadata(null));
		CommandParameterProperty = DependencyProperty.Register("CommandParameter", typeof(object), typeof(DropDownButton), new PropertyMetadata(null));
		ContentProperty = DependencyProperty.Register("Content", typeof(object), typeof(DropDownButton));
		ContentTemplateProperty = DependencyProperty.Register("ContentTemplate", typeof(DataTemplate), typeof(DropDownButton), new FrameworkPropertyMetadata((object)null));
		ContentTemplateSelectorProperty = DependencyProperty.Register("ContentTemplateSelector", typeof(DataTemplateSelector), typeof(DropDownButton), new FrameworkPropertyMetadata((object)null));
		ContentStringFormatProperty = DependencyProperty.Register("ContentStringFormat", typeof(string), typeof(DropDownButton), new FrameworkPropertyMetadata((object)null));
		ButtonStyleProperty = DependencyProperty.Register("ButtonStyle", typeof(Style), typeof(DropDownButton), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsArrange | FrameworkPropertyMetadataOptions.Inherits));
		MenuStyleProperty = DependencyProperty.Register("MenuStyle", typeof(Style), typeof(DropDownButton), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsArrange | FrameworkPropertyMetadataOptions.Inherits));
		ArrowBrushProperty = DependencyProperty.Register("ArrowBrush", typeof(Brush), typeof(DropDownButton), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));
		ArrowMouseOverBrushProperty = DependencyProperty.Register("ArrowMouseOverBrush", typeof(Brush), typeof(DropDownButton), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));
		ArrowPressedBrushProperty = DependencyProperty.Register("ArrowPressedBrush", typeof(Brush), typeof(DropDownButton), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));
		ArrowVisibilityProperty = DependencyProperty.Register("ArrowVisibility", typeof(Visibility), typeof(DropDownButton), new FrameworkPropertyMetadata(Visibility.Visible, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsArrange));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(DropDownButton), new FrameworkPropertyMetadata(typeof(DropDownButton)));
	}

	private void OnCommandChanged(ICommand oldCommand, ICommand newCommand)
	{
		if (oldCommand != null)
		{
			UnhookCommand(oldCommand);
		}
		if (newCommand != null)
		{
			HookCommand(newCommand);
		}
	}

	private void UnhookCommand(ICommand command)
	{
		CanExecuteChangedEventManager.RemoveHandler(command, OnCanExecuteChanged);
		UpdateCanExecute();
	}

	private void HookCommand(ICommand command)
	{
		CanExecuteChangedEventManager.AddHandler(command, OnCanExecuteChanged);
		UpdateCanExecute();
	}

	private void OnCanExecuteChanged(object sender, EventArgs e)
	{
		UpdateCanExecute();
	}

	private void UpdateCanExecute()
	{
		CanExecute = Command == null || CommandHelpers.CanExecuteCommandSource(this);
	}

	private void ButtonClick(object sender, RoutedEventArgs e)
	{
		CommandHelpers.ExecuteCommandSource(this);
		ContextMenu contextMenu = this.contextMenu;
		if (contextMenu != null && contextMenu.HasItems)
		{
			SetCurrentValue(IsExpandedProperty, BooleanBoxes.TrueBox);
		}
		e.RoutedEvent = ClickEvent;
		RaiseEvent(e);
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		if (button != null)
		{
			button.Click -= ButtonClick;
		}
		button = GetTemplateChild("PART_Button") as Button;
		if (button != null)
		{
			button.Click += ButtonClick;
		}
		GroupStyle.CollectionChanged -= OnGroupStyleCollectionChanged;
		contextMenu = GetTemplateChild("PART_Menu") as ContextMenu;
		if (contextMenu == null)
		{
			return;
		}
		foreach (GroupStyle item in GroupStyle)
		{
			contextMenu.GroupStyle.Add(item);
		}
		GroupStyle.CollectionChanged += OnGroupStyleCollectionChanged;
		if (Items == null || ItemsSource != null)
		{
			return;
		}
		foreach (object item2 in (IEnumerable)Items)
		{
			TryRemoveVisualFromOldTree(item2);
			contextMenu.Items.Add(item2);
		}
	}

	private void OnGroupStyleCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		if (e.OldItems != null)
		{
			foreach (GroupStyle item in e.OldItems.OfType<GroupStyle>())
			{
				contextMenu.GroupStyle.Remove(item);
			}
		}
		if (e.NewItems == null)
		{
			return;
		}
		foreach (GroupStyle item2 in e.NewItems.OfType<GroupStyle>())
		{
			contextMenu.GroupStyle.Add(item2);
		}
	}

	protected override void OnMouseRightButtonUp(MouseButtonEventArgs e)
	{
		base.OnMouseRightButtonUp(e);
		e.Handled = true;
	}

	private void TryRemoveVisualFromOldTree(object item)
	{
		if (item is Visual visual)
		{
			FrameworkElement objB = (LogicalTreeHelper.GetParent(visual) as FrameworkElement) ?? (VisualTreeHelper.GetParent(visual) as FrameworkElement);
			if (object.Equals(this, objB))
			{
				RemoveLogicalChild(visual);
				RemoveVisualChild(visual);
			}
		}
	}

	protected override void OnItemsChanged(NotifyCollectionChangedEventArgs e)
	{
		base.OnItemsChanged(e);
		if (contextMenu == null || ItemsSource != null || contextMenu.ItemsSource != null)
		{
			return;
		}
		switch (e.Action)
		{
		case NotifyCollectionChangedAction.Add:
			if (e.NewItems == null)
			{
				break;
			}
			{
				foreach (object newItem in e.NewItems)
				{
					TryRemoveVisualFromOldTree(newItem);
					contextMenu.Items.Add(newItem);
				}
				break;
			}
		case NotifyCollectionChangedAction.Remove:
			if (e.OldItems == null)
			{
				break;
			}
			{
				foreach (object oldItem in e.OldItems)
				{
					contextMenu.Items.Remove(oldItem);
				}
				break;
			}
		case NotifyCollectionChangedAction.Replace:
		case NotifyCollectionChangedAction.Move:
			if (e.OldItems != null)
			{
				foreach (object oldItem2 in e.OldItems)
				{
					contextMenu.Items.Remove(oldItem2);
				}
			}
			if (e.NewItems == null)
			{
				break;
			}
			{
				foreach (object newItem2 in e.NewItems)
				{
					TryRemoveVisualFromOldTree(newItem2);
					contextMenu.Items.Add(newItem2);
				}
				break;
			}
		case NotifyCollectionChangedAction.Reset:
			if (Items == null)
			{
				break;
			}
			contextMenu.Items.Clear();
			{
				foreach (object item in (IEnumerable)Items)
				{
					TryRemoveVisualFromOldTree(item);
					contextMenu.Items.Add(item);
				}
				break;
			}
		default:
			throw new ArgumentOutOfRangeException();
		}
	}
}
