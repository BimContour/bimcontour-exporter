using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Data;
using MahApps.Metro.Converters;

namespace MahApps.Metro.Controls;

internal class HamburgerMenuListBox : ListBox
{
	private readonly BooleanToVisibilityConverter booleanToVisibilityConverter = new BooleanToVisibilityConverter();

	static HamburgerMenuListBox()
	{
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(HamburgerMenuListBox), new FrameworkPropertyMetadata(typeof(HamburgerMenuListBox)));
	}

	protected override void PrepareContainerForItemOverride(DependencyObject element, object item)
	{
		base.PrepareContainerForItemOverride(element, item);
		if (!(element is ListBoxItem listBoxItem))
		{
			return;
		}
		if (item is IHamburgerMenuItemBase source)
		{
			listBoxItem.SetBinding(UIElement.VisibilityProperty, new Binding
			{
				Source = source,
				Path = new PropertyPath("IsVisible"),
				Converter = booleanToVisibilityConverter,
				FallbackValue = Visibility.Visible
			});
		}
		if (item is IHamburgerMenuItem source2)
		{
			listBoxItem.SetBinding(UIElement.IsEnabledProperty, new Binding
			{
				Source = source2,
				Path = new PropertyPath("IsEnabled"),
				FallbackValue = true
			});
			if (item is DependencyObject)
			{
				MultiBinding binding = new MultiBinding
				{
					Converter = HamburgerMenuItemAccessibleConverter.Default,
					Mode = BindingMode.OneWay,
					FallbackValue = string.Empty,
					Bindings = 
					{
						(BindingBase)new Binding
						{
							Source = source2,
							Path = new PropertyPath("ToolTip"),
							Mode = BindingMode.OneWay,
							FallbackValue = string.Empty
						},
						(BindingBase)new Binding
						{
							Source = source2,
							Path = new PropertyPath(AutomationProperties.HelpTextProperty),
							Mode = BindingMode.OneWay,
							FallbackValue = string.Empty
						}
					}
				};
				listBoxItem.SetBinding(AutomationProperties.HelpTextProperty, binding);
				listBoxItem.SetBinding(AutomationProperties.LabeledByProperty, new Binding
				{
					Source = source2,
					Path = new PropertyPath(AutomationProperties.LabeledByProperty),
					Mode = BindingMode.OneWay,
					FallbackValue = null
				});
				MultiBinding binding2 = new MultiBinding
				{
					Converter = HamburgerMenuItemAccessibleConverter.Default,
					Mode = BindingMode.OneWay,
					FallbackValue = string.Empty,
					Bindings = 
					{
						(BindingBase)new Binding
						{
							Source = source2,
							Path = new PropertyPath("Label"),
							Mode = BindingMode.OneWay,
							FallbackValue = string.Empty
						},
						(BindingBase)new Binding
						{
							Source = source2,
							Path = new PropertyPath(AutomationProperties.NameProperty),
							Mode = BindingMode.OneWay,
							FallbackValue = string.Empty
						}
					}
				};
				listBoxItem.SetBinding(AutomationProperties.NameProperty, binding2);
			}
			else
			{
				listBoxItem.SetBinding(AutomationProperties.HelpTextProperty, new Binding
				{
					Source = source2,
					Path = new PropertyPath("ToolTip"),
					Mode = BindingMode.OneWay,
					FallbackValue = string.Empty
				});
				listBoxItem.SetBinding(AutomationProperties.NameProperty, new Binding
				{
					Source = source2,
					Path = new PropertyPath("Label"),
					Mode = BindingMode.OneWay,
					FallbackValue = string.Empty
				});
			}
		}
		if (item is IHamburgerMenuHeaderItem source3)
		{
			if (item is DependencyObject)
			{
				listBoxItem.SetBinding(AutomationProperties.HelpTextProperty, new Binding
				{
					Source = source3,
					Path = new PropertyPath(AutomationProperties.HelpTextProperty),
					Mode = BindingMode.OneWay,
					FallbackValue = string.Empty
				});
				listBoxItem.SetBinding(AutomationProperties.LabeledByProperty, new Binding
				{
					Source = source3,
					Path = new PropertyPath(AutomationProperties.LabeledByProperty),
					Mode = BindingMode.OneWay,
					FallbackValue = null
				});
				MultiBinding binding3 = new MultiBinding
				{
					Converter = HamburgerMenuItemAccessibleConverter.Default,
					Mode = BindingMode.OneWay,
					FallbackValue = string.Empty,
					Bindings = 
					{
						(BindingBase)new Binding
						{
							Source = source3,
							Path = new PropertyPath("Label"),
							Mode = BindingMode.OneWay,
							FallbackValue = string.Empty
						},
						(BindingBase)new Binding
						{
							Source = source3,
							Path = new PropertyPath(AutomationProperties.NameProperty),
							Mode = BindingMode.OneWay,
							FallbackValue = string.Empty
						}
					}
				};
				listBoxItem.SetBinding(AutomationProperties.NameProperty, binding3);
			}
			else
			{
				listBoxItem.SetBinding(AutomationProperties.NameProperty, new Binding
				{
					Source = source3,
					Path = new PropertyPath("Label"),
					Mode = BindingMode.OneWay,
					FallbackValue = string.Empty
				});
			}
		}
	}

	protected override void ClearContainerForItemOverride(DependencyObject element, object item)
	{
		base.ClearContainerForItemOverride(element, item);
		if (element is ListBoxItem target)
		{
			BindingOperations.ClearBinding(target, UIElement.VisibilityProperty);
			BindingOperations.ClearBinding(target, UIElement.IsEnabledProperty);
			BindingOperations.ClearBinding(target, AutomationProperties.HelpTextProperty);
			BindingOperations.ClearBinding(target, AutomationProperties.LabeledByProperty);
			BindingOperations.ClearBinding(target, AutomationProperties.NameProperty);
		}
	}
}
