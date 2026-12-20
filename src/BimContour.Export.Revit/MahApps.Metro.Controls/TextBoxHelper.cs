using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using MahApps.Metro.Behaviors;
using MahApps.Metro.ValueBoxes;

namespace MahApps.Metro.Controls;

internal class TextBoxHelper
{
	public static readonly DependencyProperty IsMonitoringProperty = DependencyProperty.RegisterAttached("IsMonitoring", typeof(bool), typeof(TextBoxHelper), new UIPropertyMetadata(BooleanBoxes.FalseBox, OnIsMonitoringChanged));

	public static readonly DependencyProperty WatermarkProperty = DependencyProperty.RegisterAttached("Watermark", typeof(string), typeof(TextBoxHelper), new UIPropertyMetadata(string.Empty));

	public static readonly DependencyProperty WatermarkAlignmentProperty = DependencyProperty.RegisterAttached("WatermarkAlignment", typeof(TextAlignment), typeof(TextBoxHelper), new FrameworkPropertyMetadata(TextAlignment.Left, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.Inherits));

	public static readonly DependencyProperty WatermarkTrimmingProperty = DependencyProperty.RegisterAttached("WatermarkTrimming", typeof(TextTrimming), typeof(TextBoxHelper), new FrameworkPropertyMetadata(TextTrimming.None, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender));

	public static readonly DependencyProperty WatermarkWrappingProperty = DependencyProperty.RegisterAttached("WatermarkWrapping", typeof(TextWrapping), typeof(TextBoxHelper), new FrameworkPropertyMetadata(TextWrapping.NoWrap, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender));

	public static readonly DependencyProperty UseFloatingWatermarkProperty = DependencyProperty.RegisterAttached("UseFloatingWatermark", typeof(bool), typeof(TextBoxHelper), new FrameworkPropertyMetadata(BooleanBoxes.FalseBox, ButtonCommandOrClearTextChanged));

	public static readonly DependencyProperty TextLengthProperty = DependencyProperty.RegisterAttached("TextLength", typeof(int), typeof(TextBoxHelper), new UIPropertyMetadata(0));

	public static readonly DependencyProperty ClearTextButtonProperty = DependencyProperty.RegisterAttached("ClearTextButton", typeof(bool), typeof(TextBoxHelper), new FrameworkPropertyMetadata(BooleanBoxes.FalseBox, ButtonCommandOrClearTextChanged));

	public static readonly DependencyProperty TextButtonProperty = DependencyProperty.RegisterAttached("TextButton", typeof(bool), typeof(TextBoxHelper), new FrameworkPropertyMetadata(BooleanBoxes.FalseBox, ButtonCommandOrClearTextChanged));

	public static readonly DependencyProperty ButtonsAlignmentProperty = DependencyProperty.RegisterAttached("ButtonsAlignment", typeof(ButtonsAlignment), typeof(TextBoxHelper), new FrameworkPropertyMetadata(ButtonsAlignment.Right, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsArrange));

	public static readonly DependencyProperty IsClearTextButtonBehaviorEnabledProperty = DependencyProperty.RegisterAttached("IsClearTextButtonBehaviorEnabled", typeof(bool), typeof(TextBoxHelper), new FrameworkPropertyMetadata(BooleanBoxes.FalseBox, IsClearTextButtonBehaviorEnabledChanged));

	public static readonly DependencyProperty ButtonWidthProperty = DependencyProperty.RegisterAttached("ButtonWidth", typeof(double), typeof(TextBoxHelper), new FrameworkPropertyMetadata(22.0, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsArrange | FrameworkPropertyMetadataOptions.Inherits));

	public static readonly DependencyProperty ButtonCommandProperty = DependencyProperty.RegisterAttached("ButtonCommand", typeof(ICommand), typeof(TextBoxHelper), new FrameworkPropertyMetadata(null, ButtonCommandOrClearTextChanged));

	public static readonly DependencyProperty ButtonCommandParameterProperty = DependencyProperty.RegisterAttached("ButtonCommandParameter", typeof(object), typeof(TextBoxHelper), new FrameworkPropertyMetadata(null));

	public static readonly DependencyProperty ButtonContentProperty = DependencyProperty.RegisterAttached("ButtonContent", typeof(object), typeof(TextBoxHelper), new FrameworkPropertyMetadata("r"));

	public static readonly DependencyProperty ButtonContentTemplateProperty = DependencyProperty.RegisterAttached("ButtonContentTemplate", typeof(DataTemplate), typeof(TextBoxHelper), new FrameworkPropertyMetadata((object)null));

	public static readonly DependencyProperty ButtonTemplateProperty = DependencyProperty.RegisterAttached("ButtonTemplate", typeof(ControlTemplate), typeof(TextBoxHelper), new FrameworkPropertyMetadata(null));

	public static readonly DependencyProperty ButtonFontFamilyProperty = DependencyProperty.RegisterAttached("ButtonFontFamily", typeof(FontFamily), typeof(TextBoxHelper), new FrameworkPropertyMetadata(new FontFamilyConverter().ConvertFromString("Marlett")));

	public static readonly DependencyProperty ButtonFontSizeProperty = DependencyProperty.RegisterAttached("ButtonFontSize", typeof(double), typeof(TextBoxHelper), new FrameworkPropertyMetadata(SystemFonts.MessageFontSize));

	public static readonly DependencyProperty SelectAllOnFocusProperty = DependencyProperty.RegisterAttached("SelectAllOnFocus", typeof(bool), typeof(TextBoxHelper), new FrameworkPropertyMetadata(BooleanBoxes.FalseBox));

	public static readonly DependencyProperty IsWaitingForDataProperty = DependencyProperty.RegisterAttached("IsWaitingForData", typeof(bool), typeof(TextBoxHelper), new UIPropertyMetadata(BooleanBoxes.FalseBox));

	public static readonly DependencyProperty HasTextProperty = DependencyProperty.RegisterAttached("HasText", typeof(bool), typeof(TextBoxHelper), new FrameworkPropertyMetadata(BooleanBoxes.FalseBox, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsArrange | FrameworkPropertyMetadataOptions.AffectsRender));

	public static readonly DependencyProperty IsSpellCheckContextMenuEnabledProperty = DependencyProperty.RegisterAttached("IsSpellCheckContextMenuEnabled", typeof(bool), typeof(TextBoxHelper), new FrameworkPropertyMetadata(BooleanBoxes.FalseBox, IsSpellCheckContextMenuEnabledChanged));

	public static readonly DependencyProperty AutoWatermarkProperty = DependencyProperty.RegisterAttached("AutoWatermark", typeof(bool), typeof(TextBoxHelper), new PropertyMetadata(BooleanBoxes.FalseBox, OnAutoWatermarkChanged));

	private static readonly Dictionary<Type, DependencyProperty> AutoWatermarkPropertyMapping = new Dictionary<Type, DependencyProperty>
	{
		{
			typeof(TextBox),
			TextBox.TextProperty
		},
		{
			typeof(ComboBox),
			Selector.SelectedItemProperty
		},
		{
			typeof(NumericUpDown),
			NumericUpDown.ValueProperty
		},
		{
			typeof(HotKeyBox),
			HotKeyBox.HotKeyProperty
		},
		{
			typeof(DatePicker),
			DatePicker.SelectedDateProperty
		},
		{
			typeof(TimePicker),
			TimePickerBase.SelectedDateTimeProperty
		},
		{
			typeof(DateTimePicker),
			TimePickerBase.SelectedDateTimeProperty
		},
		{
			typeof(ColorPicker),
			ColorPickerBase.SelectedColorProperty
		},
		{
			typeof(ColorCanvas),
			ColorPickerBase.SelectedColorProperty
		}
	};

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(TextBoxBase))]
	public static bool GetIsSpellCheckContextMenuEnabled(UIElement element)
	{
		return (bool)element.GetValue(IsSpellCheckContextMenuEnabledProperty);
	}

	[AttachedPropertyBrowsableForType(typeof(TextBoxBase))]
	public static void SetIsSpellCheckContextMenuEnabled(UIElement element, bool value)
	{
		element.SetValue(IsSpellCheckContextMenuEnabledProperty, BooleanBoxes.Box(value));
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(TextBox))]
	[AttachedPropertyBrowsableForType(typeof(ComboBox))]
	[AttachedPropertyBrowsableForType(typeof(DatePicker))]
	[AttachedPropertyBrowsableForType(typeof(TimePickerBase))]
	[AttachedPropertyBrowsableForType(typeof(NumericUpDown))]
	[AttachedPropertyBrowsableForType(typeof(HotKeyBox))]
	[AttachedPropertyBrowsableForType(typeof(ColorPicker))]
	public static bool GetAutoWatermark(DependencyObject element)
	{
		return (bool)element.GetValue(AutoWatermarkProperty);
	}

	public static void SetAutoWatermark(DependencyObject element, bool value)
	{
		element.SetValue(AutoWatermarkProperty, BooleanBoxes.Box(value));
	}

	private static void OnAutoWatermarkChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		FrameworkElement frameworkElement = d as FrameworkElement;
		bool? flag = e.NewValue as bool?;
		if (frameworkElement == null)
		{
			return;
		}
		if (flag == true)
		{
			if (frameworkElement.IsLoaded)
			{
				OnControlWithAutoWatermarkSupportLoaded(frameworkElement, new RoutedEventArgs());
			}
			else
			{
				frameworkElement.Loaded += OnControlWithAutoWatermarkSupportLoaded;
			}
		}
		else
		{
			frameworkElement.Loaded -= OnControlWithAutoWatermarkSupportLoaded;
		}
	}

	private static void OnControlWithAutoWatermarkSupportLoaded(object o, RoutedEventArgs routedEventArgs)
	{
		FrameworkElement frameworkElement = (FrameworkElement)o;
		frameworkElement.Loaded -= OnControlWithAutoWatermarkSupportLoaded;
		if (!AutoWatermarkPropertyMapping.TryGetValue(frameworkElement.GetType(), out var value))
		{
			throw new NotSupportedException(string.Format("{0} is not supported for {1}", "AutoWatermarkProperty", frameworkElement.GetType()));
		}
		PropertyInfo propertyInfo = ResolvePropertyFromBindingExpression(frameworkElement.GetBindingExpression(value));
		if (propertyInfo != null)
		{
			DisplayAttribute customAttribute = propertyInfo.GetCustomAttribute<DisplayAttribute>();
			if (customAttribute != null)
			{
				frameworkElement.SetCurrentValue(WatermarkProperty, customAttribute.GetPrompt());
			}
		}
	}

	private static PropertyInfo ResolvePropertyFromBindingExpression(BindingExpression bindingExpression)
	{
		if (bindingExpression != null)
		{
			if (bindingExpression.Status == BindingStatus.PathError)
			{
				return null;
			}
			string resolvedSourcePropertyName = bindingExpression.ResolvedSourcePropertyName;
			if (!string.IsNullOrEmpty(resolvedSourcePropertyName))
			{
				Type type = bindingExpression.ResolvedSource?.GetType();
				if (type != null)
				{
					return type.GetProperty(resolvedSourcePropertyName, BindingFlags.Instance | BindingFlags.Public);
				}
			}
		}
		return null;
	}

	private static void IsSpellCheckContextMenuEnabledChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (!(d is TextBoxBase textBoxBase))
		{
			throw new InvalidOperationException("The property 'IsSpellCheckContextMenuEnabled' may only be set on TextBoxBase elements.");
		}
		if (e.OldValue != e.NewValue)
		{
			textBoxBase.SetCurrentValue(SpellCheck.IsEnabledProperty, BooleanBoxes.Box((bool)e.NewValue));
			if ((bool)e.NewValue)
			{
				textBoxBase.ContextMenuOpening += TextBoxBaseContextMenuOpening;
				textBoxBase.LostFocus += TextBoxBaseLostFocus;
				textBoxBase.ContextMenuClosing += TextBoxBaseContextMenuClosing;
			}
			else
			{
				textBoxBase.ContextMenuOpening -= TextBoxBaseContextMenuOpening;
				textBoxBase.LostFocus -= TextBoxBaseLostFocus;
				textBoxBase.ContextMenuClosing -= TextBoxBaseContextMenuClosing;
			}
		}
	}

	private static void TextBoxBaseLostFocus(object sender, RoutedEventArgs e)
	{
		RemoveSpellCheckMenuItems((sender as FrameworkElement)?.ContextMenu);
	}

	private static void TextBoxBaseContextMenuClosing(object sender, ContextMenuEventArgs e)
	{
		RemoveSpellCheckMenuItems((sender as FrameworkElement)?.ContextMenu);
	}

	private static void TextBoxBaseContextMenuOpening(object sender, ContextMenuEventArgs e)
	{
		TextBoxBase textBoxBase = (TextBoxBase)sender;
		ContextMenu contextMenu = textBoxBase.ContextMenu;
		if (contextMenu == null)
		{
			return;
		}
		RemoveSpellCheckMenuItems(contextMenu);
		if (!SpellCheck.GetIsEnabled(textBoxBase))
		{
			return;
		}
		int insertIndex = 0;
		TextBox textBox = textBoxBase as TextBox;
		RichTextBox richTextBox = textBoxBase as RichTextBox;
		SpellingError spellingError = ((textBox != null) ? textBox.GetSpellingError(textBox.CaretIndex) : richTextBox?.GetSpellingError(richTextBox.CaretPosition));
		if (spellingError == null)
		{
			return;
		}
		Style style = contextMenu.TryFindResource(Spelling.SuggestionMenuItemStyleKey) as Style;
		List<string> list = spellingError.Suggestions.ToList();
		MenuItem menuItem;
		if (list.Any())
		{
			foreach (string item in list)
			{
				menuItem = new MenuItem();
				menuItem.Command = EditingCommands.CorrectSpellingError;
				menuItem.CommandParameter = item;
				menuItem.CommandTarget = textBoxBase;
				menuItem.Style = style;
				menuItem.Tag = typeof(Spelling);
				MenuItem insertItem = menuItem;
				contextMenu.Items.Insert(insertIndex++, insertItem);
			}
		}
		else
		{
			contextMenu.Items.Insert(insertIndex++, new MenuItem
			{
				Style = (contextMenu.TryFindResource(Spelling.NoSuggestionsMenuItemStyleKey) as Style),
				Tag = typeof(Spelling)
			});
		}
		contextMenu.Items.Insert(insertIndex++, new Separator
		{
			Style = (contextMenu.TryFindResource(Spelling.SeparatorStyleKey) as Style),
			Tag = typeof(Spelling)
		});
		menuItem = new MenuItem();
		menuItem.Command = EditingCommands.IgnoreSpellingError;
		menuItem.CommandTarget = textBoxBase;
		menuItem.Style = contextMenu.TryFindResource(Spelling.IgnoreAllMenuItemStyleKey) as Style;
		menuItem.Tag = typeof(Spelling);
		MenuItem insertItem2 = menuItem;
		contextMenu.Items.Insert(insertIndex++, insertItem2);
		contextMenu.Items.Insert(insertIndex, new Separator
		{
			Style = (contextMenu.TryFindResource(Spelling.SeparatorStyleKey) as Style),
			Tag = typeof(Spelling)
		});
	}

	private static void RemoveSpellCheckMenuItems(ContextMenu contextMenu)
	{
		if (contextMenu == null)
		{
			return;
		}
		List<FrameworkElement> list = (from item in contextMenu.Items.OfType<FrameworkElement>()
			where item.Tag == typeof(Spelling)
			select item).ToList();
		foreach (FrameworkElement item in list)
		{
			contextMenu.Items.Remove(item);
		}
	}

	public static void SetIsWaitingForData(DependencyObject obj, bool value)
	{
		obj.SetValue(IsWaitingForDataProperty, BooleanBoxes.Box(value));
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(TextBoxBase))]
	[AttachedPropertyBrowsableForType(typeof(PasswordBox))]
	public static bool GetIsWaitingForData(DependencyObject obj)
	{
		return (bool)obj.GetValue(IsWaitingForDataProperty);
	}

	public static void SetSelectAllOnFocus(DependencyObject obj, bool value)
	{
		obj.SetValue(SelectAllOnFocusProperty, BooleanBoxes.Box(value));
	}

	public static bool GetSelectAllOnFocus(DependencyObject obj)
	{
		return (bool)obj.GetValue(SelectAllOnFocusProperty);
	}

	public static void SetIsMonitoring(DependencyObject obj, bool value)
	{
		obj.SetValue(IsMonitoringProperty, BooleanBoxes.Box(value));
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(TextBoxBase))]
	[AttachedPropertyBrowsableForType(typeof(PasswordBox))]
	[AttachedPropertyBrowsableForType(typeof(ComboBox))]
	[AttachedPropertyBrowsableForType(typeof(DatePicker))]
	[AttachedPropertyBrowsableForType(typeof(TimePickerBase))]
	[AttachedPropertyBrowsableForType(typeof(NumericUpDown))]
	[AttachedPropertyBrowsableForType(typeof(HotKeyBox))]
	[AttachedPropertyBrowsableForType(typeof(ColorPicker))]
	public static string GetWatermark(DependencyObject obj)
	{
		return (string)obj.GetValue(WatermarkProperty);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(TextBoxBase))]
	[AttachedPropertyBrowsableForType(typeof(PasswordBox))]
	[AttachedPropertyBrowsableForType(typeof(ComboBox))]
	[AttachedPropertyBrowsableForType(typeof(DatePicker))]
	[AttachedPropertyBrowsableForType(typeof(TimePickerBase))]
	[AttachedPropertyBrowsableForType(typeof(NumericUpDown))]
	[AttachedPropertyBrowsableForType(typeof(HotKeyBox))]
	[AttachedPropertyBrowsableForType(typeof(ColorPicker))]
	public static void SetWatermark(DependencyObject obj, string value)
	{
		obj.SetValue(WatermarkProperty, value);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(TextBoxBase))]
	[AttachedPropertyBrowsableForType(typeof(PasswordBox))]
	[AttachedPropertyBrowsableForType(typeof(ComboBox))]
	[AttachedPropertyBrowsableForType(typeof(DatePicker))]
	[AttachedPropertyBrowsableForType(typeof(TimePickerBase))]
	[AttachedPropertyBrowsableForType(typeof(NumericUpDown))]
	[AttachedPropertyBrowsableForType(typeof(HotKeyBox))]
	[AttachedPropertyBrowsableForType(typeof(ColorPicker))]
	public static TextAlignment GetWatermarkAlignment(DependencyObject obj)
	{
		return (TextAlignment)obj.GetValue(WatermarkAlignmentProperty);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(TextBoxBase))]
	[AttachedPropertyBrowsableForType(typeof(PasswordBox))]
	[AttachedPropertyBrowsableForType(typeof(ComboBox))]
	[AttachedPropertyBrowsableForType(typeof(DatePicker))]
	[AttachedPropertyBrowsableForType(typeof(TimePickerBase))]
	[AttachedPropertyBrowsableForType(typeof(NumericUpDown))]
	[AttachedPropertyBrowsableForType(typeof(HotKeyBox))]
	[AttachedPropertyBrowsableForType(typeof(ColorPicker))]
	public static void SetWatermarkAlignment(DependencyObject obj, TextAlignment value)
	{
		obj.SetValue(WatermarkAlignmentProperty, value);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(TextBoxBase))]
	[AttachedPropertyBrowsableForType(typeof(PasswordBox))]
	[AttachedPropertyBrowsableForType(typeof(ComboBox))]
	[AttachedPropertyBrowsableForType(typeof(DatePicker))]
	[AttachedPropertyBrowsableForType(typeof(TimePickerBase))]
	[AttachedPropertyBrowsableForType(typeof(NumericUpDown))]
	[AttachedPropertyBrowsableForType(typeof(HotKeyBox))]
	[AttachedPropertyBrowsableForType(typeof(ColorPicker))]
	public static TextTrimming GetWatermarkTrimming(DependencyObject obj)
	{
		return (TextTrimming)obj.GetValue(WatermarkTrimmingProperty);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(TextBoxBase))]
	[AttachedPropertyBrowsableForType(typeof(PasswordBox))]
	[AttachedPropertyBrowsableForType(typeof(ComboBox))]
	[AttachedPropertyBrowsableForType(typeof(DatePicker))]
	[AttachedPropertyBrowsableForType(typeof(TimePickerBase))]
	[AttachedPropertyBrowsableForType(typeof(NumericUpDown))]
	[AttachedPropertyBrowsableForType(typeof(HotKeyBox))]
	[AttachedPropertyBrowsableForType(typeof(ColorPicker))]
	public static void SetWatermarkTrimming(DependencyObject obj, TextTrimming value)
	{
		obj.SetValue(WatermarkTrimmingProperty, value);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(TextBoxBase))]
	public static TextWrapping GetWatermarkWrapping(DependencyObject obj)
	{
		return (TextWrapping)obj.GetValue(WatermarkWrappingProperty);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(TextBoxBase))]
	public static void SetWatermarkWrapping(DependencyObject obj, TextWrapping value)
	{
		obj.SetValue(WatermarkWrappingProperty, value);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(TextBoxBase))]
	[AttachedPropertyBrowsableForType(typeof(PasswordBox))]
	[AttachedPropertyBrowsableForType(typeof(ComboBox))]
	[AttachedPropertyBrowsableForType(typeof(NumericUpDown))]
	[AttachedPropertyBrowsableForType(typeof(HotKeyBox))]
	[AttachedPropertyBrowsableForType(typeof(ColorPicker))]
	public static bool GetUseFloatingWatermark(DependencyObject obj)
	{
		return (bool)obj.GetValue(UseFloatingWatermarkProperty);
	}

	public static void SetUseFloatingWatermark(DependencyObject obj, bool value)
	{
		obj.SetValue(UseFloatingWatermarkProperty, BooleanBoxes.Box(value));
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(TextBoxBase))]
	[AttachedPropertyBrowsableForType(typeof(PasswordBox))]
	[AttachedPropertyBrowsableForType(typeof(ComboBox))]
	[AttachedPropertyBrowsableForType(typeof(DatePicker))]
	[AttachedPropertyBrowsableForType(typeof(NumericUpDown))]
	public static bool GetHasText(DependencyObject obj)
	{
		return (bool)obj.GetValue(HasTextProperty);
	}

	public static void SetHasText(DependencyObject obj, bool value)
	{
		obj.SetValue(HasTextProperty, BooleanBoxes.Box(value));
	}

	private static void OnIsMonitoringChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		RichTextBox richTextBox = d as RichTextBox;
		if (richTextBox != null)
		{
			if ((bool)e.NewValue)
			{
				richTextBox.BeginInvoke(() =>
				{
					RichTextBox_TextChanged(richTextBox, new TextChangedEventArgs(TextBoxBase.TextChangedEvent, UndoAction.None));
				});
				richTextBox.TextChanged += RichTextBox_TextChanged;
				richTextBox.GotFocus += TextBoxGotFocus;
				richTextBox.PreviewMouseLeftButtonDown += UIElementPreviewMouseLeftButtonDown;
			}
			else
			{
				richTextBox.TextChanged -= RichTextBox_TextChanged;
				richTextBox.GotFocus -= TextBoxGotFocus;
				richTextBox.PreviewMouseLeftButtonDown -= UIElementPreviewMouseLeftButtonDown;
			}
			return;
		}
		TextBox textBox = d as TextBox;
		if (textBox != null)
		{
			if ((bool)e.NewValue)
			{
				textBox.BeginInvoke(() =>
				{
					TextChanged(textBox, new TextChangedEventArgs(TextBoxBase.TextChangedEvent, UndoAction.None));
				});
				textBox.TextChanged += TextChanged;
				textBox.GotFocus += TextBoxGotFocus;
				textBox.PreviewMouseLeftButtonDown += UIElementPreviewMouseLeftButtonDown;
			}
			else
			{
				textBox.TextChanged -= TextChanged;
				textBox.GotFocus -= TextBoxGotFocus;
				textBox.PreviewMouseLeftButtonDown -= UIElementPreviewMouseLeftButtonDown;
			}
			return;
		}
		PasswordBox passBox = d as PasswordBox;
		if (passBox != null)
		{
			if ((bool)e.NewValue)
			{
				passBox.BeginInvoke(() =>
				{
					PasswordChanged(passBox, new RoutedEventArgs(PasswordBox.PasswordChangedEvent, passBox));
				});
				passBox.PasswordChanged += PasswordChanged;
				passBox.GotFocus += PasswordGotFocus;
				passBox.PreviewMouseLeftButtonDown += UIElementPreviewMouseLeftButtonDown;
			}
			else
			{
				passBox.PasswordChanged -= PasswordChanged;
				passBox.GotFocus -= PasswordGotFocus;
				passBox.PreviewMouseLeftButtonDown -= UIElementPreviewMouseLeftButtonDown;
			}
			return;
		}
		NumericUpDown numericUpDown = d as NumericUpDown;
		if (numericUpDown != null)
		{
			if ((bool)e.NewValue)
			{
				numericUpDown.BeginInvoke(() =>
				{
					OnNumericUpDownValueChaged(numericUpDown, new RoutedEventArgs(NumericUpDown.ValueChangedEvent, numericUpDown));
				});
				numericUpDown.ValueChanged += OnNumericUpDownValueChaged;
			}
			else
			{
				numericUpDown.ValueChanged -= OnNumericUpDownValueChaged;
			}
		}
		else if (d is TimePickerBase timePickerBase)
		{
			if ((bool)e.NewValue)
			{
				timePickerBase.SelectedDateTimeChanged += OnTimePickerBaseSelectedDateTimeChanged;
			}
			else
			{
				timePickerBase.SelectedDateTimeChanged -= OnTimePickerBaseSelectedDateTimeChanged;
			}
		}
		else if (d is DatePicker datePicker)
		{
			if ((bool)e.NewValue)
			{
				datePicker.SelectedDateChanged += OnDatePickerBaseSelectedDateChanged;
			}
			else
			{
				datePicker.SelectedDateChanged -= OnDatePickerBaseSelectedDateChanged;
			}
		}
	}

	private static void RichTextBox_TextChanged(object sender, TextChangedEventArgs e)
	{
		if (sender is RichTextBox richTextBoxTextLength)
		{
			SetRichTextBoxTextLength(richTextBoxTextLength);
		}
	}

	private static void SetTextLength<TDependencyObject>(TDependencyObject sender, Func<TDependencyObject, int> funcTextLength) where TDependencyObject : DependencyObject
	{
		if (sender != null)
		{
			int num = funcTextLength(sender);
			sender.SetValue(TextLengthProperty, num);
			sender.SetValue(HasTextProperty, BooleanBoxes.Box(num >= 1));
		}
	}

	private static void TextChanged(object sender, RoutedEventArgs e)
	{
		SetTextLength(sender as TextBox, (TextBox textBox) => textBox.Text.Length);
	}

	private static void OnNumericUpDownValueChaged(object sender, RoutedEventArgs e)
	{
		SetTextLength(sender as NumericUpDown, (NumericUpDown numericUpDown) => numericUpDown.Value.HasValue ? 1 : 0);
	}

	private static void PasswordChanged(object sender, RoutedEventArgs e)
	{
		SetTextLength(sender as PasswordBox, (PasswordBox passwordBox) => passwordBox.Password.Length);
	}

	private static void OnDatePickerBaseSelectedDateChanged(object sender, RoutedEventArgs e)
	{
		SetTextLength(sender as DatePicker, (DatePicker timePickerBase) => timePickerBase.SelectedDate.HasValue ? 1 : 0);
	}

	private static void OnTimePickerBaseSelectedDateTimeChanged(object sender, RoutedEventArgs e)
	{
		SetTextLength(sender as TimePickerBase, (TimePickerBase timePickerBase) => timePickerBase.SelectedDateTime.HasValue ? 1 : 0);
	}

	private static void TextBoxGotFocus(object sender, RoutedEventArgs e)
	{
		ControlGotFocus(sender as TextBoxBase, (TextBoxBase textBox) =>
		{
			textBox.SelectAll();
		});
	}

	private static void UIElementPreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		if (sender is UIElement { IsKeyboardFocusWithin: false } uIElement && GetSelectAllOnFocus(uIElement))
		{
			uIElement.Focus();
			e.Handled = true;
		}
	}

	private static void PasswordGotFocus(object sender, RoutedEventArgs e)
	{
		ControlGotFocus(sender as PasswordBox, (PasswordBox passwordBox) =>
		{
			passwordBox.SelectAll();
		});
	}

	private static void ControlGotFocus<TDependencyObject>(TDependencyObject sender, Action<TDependencyObject> action) where TDependencyObject : DependencyObject
	{
		if (sender != null && GetSelectAllOnFocus(sender))
		{
			sender.Dispatcher.BeginInvoke(action, sender);
		}
	}

	[Category("MahApps.Metro")]
	public static bool GetClearTextButton(DependencyObject d)
	{
		return (bool)d.GetValue(ClearTextButtonProperty);
	}

	public static void SetClearTextButton(DependencyObject obj, bool value)
	{
		obj.SetValue(ClearTextButtonProperty, BooleanBoxes.Box(value));
	}

	[Category("MahApps.Metro")]
	public static bool GetTextButton(DependencyObject d)
	{
		return (bool)d.GetValue(TextButtonProperty);
	}

	public static void SetTextButton(DependencyObject obj, bool value)
	{
		obj.SetValue(TextButtonProperty, BooleanBoxes.Box(value));
	}

	[Category("MahApps.Metro")]
	public static ButtonsAlignment GetButtonsAlignment(DependencyObject d)
	{
		return (ButtonsAlignment)d.GetValue(ButtonsAlignmentProperty);
	}

	public static void SetButtonsAlignment(DependencyObject obj, ButtonsAlignment value)
	{
		obj.SetValue(ButtonsAlignmentProperty, value);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(ButtonBase))]
	public static bool GetIsClearTextButtonBehaviorEnabled(Button d)
	{
		return (bool)d.GetValue(IsClearTextButtonBehaviorEnabledProperty);
	}

	[AttachedPropertyBrowsableForType(typeof(ButtonBase))]
	public static void SetIsClearTextButtonBehaviorEnabled(Button obj, bool value)
	{
		obj.SetValue(IsClearTextButtonBehaviorEnabledProperty, BooleanBoxes.Box(value));
	}

	[Category("MahApps.Metro")]
	public static double GetButtonWidth(DependencyObject obj)
	{
		return (double)obj.GetValue(ButtonWidthProperty);
	}

	public static void SetButtonWidth(DependencyObject obj, double value)
	{
		obj.SetValue(ButtonWidthProperty, value);
	}

	[Category("MahApps.Metro")]
	public static ICommand GetButtonCommand(DependencyObject d)
	{
		return (ICommand)d.GetValue(ButtonCommandProperty);
	}

	public static void SetButtonCommand(DependencyObject obj, ICommand value)
	{
		obj.SetValue(ButtonCommandProperty, value);
	}

	[Category("MahApps.Metro")]
	public static object GetButtonCommandParameter(DependencyObject d)
	{
		return d.GetValue(ButtonCommandParameterProperty);
	}

	public static void SetButtonCommandParameter(DependencyObject obj, object value)
	{
		obj.SetValue(ButtonCommandParameterProperty, value);
	}

	[Category("MahApps.Metro")]
	public static object GetButtonContent(DependencyObject d)
	{
		return d.GetValue(ButtonContentProperty);
	}

	public static void SetButtonContent(DependencyObject obj, object value)
	{
		obj.SetValue(ButtonContentProperty, value);
	}

	[Category("MahApps.Metro")]
	public static DataTemplate GetButtonContentTemplate(DependencyObject d)
	{
		return (DataTemplate)d.GetValue(ButtonContentTemplateProperty);
	}

	public static void SetButtonContentTemplate(DependencyObject obj, DataTemplate value)
	{
		obj.SetValue(ButtonContentTemplateProperty, value);
	}

	[Category("MahApps.Metro")]
	public static ControlTemplate GetButtonTemplate(DependencyObject d)
	{
		return (ControlTemplate)d.GetValue(ButtonTemplateProperty);
	}

	public static void SetButtonTemplate(DependencyObject obj, ControlTemplate value)
	{
		obj.SetValue(ButtonTemplateProperty, value);
	}

	[Category("MahApps.Metro")]
	public static FontFamily GetButtonFontFamily(DependencyObject d)
	{
		return (FontFamily)d.GetValue(ButtonFontFamilyProperty);
	}

	public static void SetButtonFontFamily(DependencyObject obj, FontFamily value)
	{
		obj.SetValue(ButtonFontFamilyProperty, value);
	}

	[Category("MahApps.Metro")]
	public static double GetButtonFontSize(DependencyObject d)
	{
		return (double)d.GetValue(ButtonFontSizeProperty);
	}

	public static void SetButtonFontSize(DependencyObject obj, double value)
	{
		obj.SetValue(ButtonFontSizeProperty, value);
	}

	private static void IsClearTextButtonBehaviorEnabledChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		Button button = d as Button;
		if (e.OldValue != e.NewValue && button != null)
		{
			button.Click -= ButtonClicked;
			if ((bool)e.NewValue)
			{
				button.Click += ButtonClicked;
			}
		}
	}

	public static void ButtonClicked(object sender, RoutedEventArgs e)
	{
		Button child = (Button)sender;
		DependencyObject dependencyObject = child.GetAncestors().FirstOrDefault((DependencyObject a) => a is RichTextBox || a is TextBox || a is PasswordBox || a is ComboBox || a is ColorPickerBase);
		ICommand buttonCommand = GetButtonCommand(dependencyObject);
		object parameter = GetButtonCommandParameter(dependencyObject) ?? dependencyObject;
		if (buttonCommand != null && buttonCommand.CanExecute(parameter))
		{
			if (dependencyObject is TextBox textBox)
			{
				textBox.GetBindingExpression(TextBox.TextProperty)?.UpdateSource();
			}
			buttonCommand.Execute(parameter);
		}
		if (!GetClearTextButton(dependencyObject))
		{
			return;
		}
		if (dependencyObject is RichTextBox { Document: var document } richTextBox)
		{
			document?.Blocks?.Clear();
			richTextBox.Selection?.Select(richTextBox.CaretPosition, richTextBox.CaretPosition);
		}
		else if (dependencyObject is TextBox textBox2)
		{
			textBox2.Clear();
			textBox2.GetBindingExpression(TextBox.TextProperty)?.UpdateSource();
		}
		else if (dependencyObject is PasswordBox passwordBox)
		{
			passwordBox.Clear();
			passwordBox.GetBindingExpression(PasswordBoxBindingBehavior.PasswordProperty)?.UpdateSource();
		}
		else if (dependencyObject is ComboBox comboBox)
		{
			if (comboBox.IsEditable)
			{
				comboBox.SetCurrentValue(ComboBox.TextProperty, string.Empty);
				comboBox.GetBindingExpression(ComboBox.TextProperty)?.UpdateSource();
			}
			comboBox.SetCurrentValue(Selector.SelectedItemProperty, null);
			comboBox.GetBindingExpression(Selector.SelectedItemProperty)?.UpdateSource();
		}
		else if (dependencyObject is ColorPickerBase colorPickerBase)
		{
			colorPickerBase.SetCurrentValue(ColorPickerBase.SelectedColorProperty, null);
		}
	}

	private static void ButtonCommandOrClearTextChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is RichTextBox richTextBox)
		{
			richTextBox.Loaded -= RichTextBoxLoaded;
			richTextBox.Loaded += RichTextBoxLoaded;
			if (richTextBox.IsLoaded)
			{
				RichTextBoxLoaded(richTextBox, new RoutedEventArgs());
			}
		}
		else if (d is TextBox textBox)
		{
			textBox.Loaded -= TextChanged;
			textBox.Loaded += TextChanged;
			if (textBox.IsLoaded)
			{
				TextChanged(textBox, new RoutedEventArgs());
			}
		}
		else if (d is PasswordBox passwordBox)
		{
			passwordBox.Loaded -= PasswordChanged;
			passwordBox.Loaded += PasswordChanged;
			if (passwordBox.IsLoaded)
			{
				PasswordChanged(passwordBox, new RoutedEventArgs());
			}
		}
		else if (d is ComboBox comboBox)
		{
			comboBox.Loaded -= ComboBoxLoaded;
			comboBox.Loaded += ComboBoxLoaded;
			if (comboBox.IsLoaded)
			{
				ComboBoxLoaded(comboBox, new RoutedEventArgs());
			}
		}
	}

	private static void RichTextBoxLoaded(object sender, RoutedEventArgs e)
	{
		if (sender is RichTextBox richTextBoxTextLength)
		{
			SetRichTextBoxTextLength(richTextBoxTextLength);
		}
	}

	private static void SetRichTextBoxTextLength(RichTextBox richTextBox)
	{
		SetTextLength(richTextBox, (RichTextBox rtb) =>
		{
			TextRange textRange = new TextRange(rtb.Document.ContentStart, rtb.Document.ContentEnd);
			string text = textRange.Text;
			int num = text.LastIndexOf(Environment.NewLine, StringComparison.InvariantCulture);
			if (num >= 0)
			{
				text = text.Remove(num);
			}
			return text.Length;
		});
	}

	private static void ComboBoxLoaded(object sender, RoutedEventArgs e)
	{
		if (sender is ComboBox comboBox)
		{
			comboBox.SetValue(HasTextProperty, BooleanBoxes.Box(!string.IsNullOrWhiteSpace(comboBox.Text) || comboBox.SelectedItem != null));
		}
	}
}
