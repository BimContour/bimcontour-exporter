using System.Windows;
using System.Windows.Controls;
using ControlzEx;
using MahApps.Metro.ValueBoxes;

namespace MahApps.Metro.Controls;

[TemplatePart(Name = "PART_ContentPresenter", Type = typeof(UIElement))]
[TemplatePart(Name = "PART_Separator", Type = typeof(UIElement))]
internal class WindowCommandsItem : ContentControl
{
	private const string PART_ContentPresenter = "PART_ContentPresenter";

	private const string PART_Separator = "PART_Separator";

	public static readonly DependencyProperty IsSeparatorVisibleProperty;

	private static readonly DependencyPropertyKey ParentWindowCommandsPropertyKey;

	public static readonly DependencyProperty ParentWindowCommandsProperty;

	internal PropertyChangeNotifier VisibilityPropertyChangeNotifier { get; set; }

	public bool IsSeparatorVisible
	{
		get
		{
			return (bool)GetValue(IsSeparatorVisibleProperty);
		}
		set
		{
			SetValue(IsSeparatorVisibleProperty, BooleanBoxes.Box(value));
		}
	}

	public WindowCommands ParentWindowCommands
	{
		get
		{
			return (WindowCommands)GetValue(ParentWindowCommandsProperty);
		}
		protected set
		{
			SetValue(ParentWindowCommandsPropertyKey, value);
		}
	}

	static WindowCommandsItem()
	{
		IsSeparatorVisibleProperty = DependencyProperty.Register("IsSeparatorVisible", typeof(bool), typeof(WindowCommandsItem), new FrameworkPropertyMetadata(BooleanBoxes.TrueBox, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsArrange | FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.Inherits));
		ParentWindowCommandsPropertyKey = DependencyProperty.RegisterReadOnly("ParentWindowCommands", typeof(WindowCommands), typeof(WindowCommandsItem), new PropertyMetadata(null));
		ParentWindowCommandsProperty = ParentWindowCommandsPropertyKey.DependencyProperty;
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(WindowCommandsItem), new FrameworkPropertyMetadata(typeof(WindowCommandsItem)));
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		WindowCommands value = ItemsControl.ItemsControlFromItemContainer(this) as WindowCommands;
		SetValue(ParentWindowCommandsPropertyKey, value);
	}
}
