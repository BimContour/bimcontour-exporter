using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Media;

namespace MaterialDesignThemes.Wpf;

internal static class TextFieldAssist
{
	public static readonly DependencyProperty TextBoxViewMarginProperty = DependencyProperty.RegisterAttached("TextBoxViewMargin", typeof(Thickness), typeof(TextFieldAssist), new FrameworkPropertyMetadata(new Thickness(double.NegativeInfinity), FrameworkPropertyMetadataOptions.Inherits, TextBoxViewMarginPropertyChangedCallback));

	public static readonly DependencyProperty DecorationVisibilityProperty = DependencyProperty.RegisterAttached("DecorationVisibility", typeof(Visibility), typeof(TextFieldAssist), new PropertyMetadata(Visibility.Visible));

	public static readonly DependencyProperty UnderlineBrushProperty = DependencyProperty.RegisterAttached("UnderlineBrush", typeof(Brush), typeof(TextFieldAssist), new PropertyMetadata(Brushes.Transparent));

	public static readonly DependencyProperty HasFilledTextFieldProperty = DependencyProperty.RegisterAttached("HasFilledTextField", typeof(bool), typeof(TextFieldAssist), new PropertyMetadata(false));

	public static readonly DependencyProperty HasOutlinedTextFieldProperty = DependencyProperty.RegisterAttached("HasOutlinedTextField", typeof(bool), typeof(TextFieldAssist), new PropertyMetadata(false));

	public static readonly DependencyProperty TextFieldCornerRadiusProperty = DependencyProperty.RegisterAttached("TextFieldCornerRadius", typeof(CornerRadius), typeof(TextFieldAssist), new PropertyMetadata(new CornerRadius(0.0)));

	public static readonly DependencyProperty UnderlineCornerRadiusProperty = DependencyProperty.RegisterAttached("UnderlineCornerRadius", typeof(CornerRadius), typeof(TextFieldAssist), new PropertyMetadata(new CornerRadius(0.0)));

	public static readonly DependencyProperty NewSpecHighlightingEnabledProperty = DependencyProperty.RegisterAttached("NewSpecHighlightingEnabled", typeof(bool), typeof(TextFieldAssist), new PropertyMetadata(false));

	public static readonly DependencyProperty RippleOnFocusEnabledProperty = DependencyProperty.RegisterAttached("RippleOnFocusEnabled", typeof(bool), typeof(TextFieldAssist), new PropertyMetadata(false));

	public static readonly DependencyProperty IncludeSpellingSuggestionsProperty = DependencyProperty.RegisterAttached("IncludeSpellingSuggestions", typeof(bool), typeof(TextFieldAssist), new PropertyMetadata(false, IncludeSpellingSuggestionsChanged));

	public static readonly DependencyProperty SuffixTextProperty = DependencyProperty.RegisterAttached("SuffixText", typeof(string), typeof(TextFieldAssist), new PropertyMetadata((object)null));

	public static readonly DependencyProperty PrefixTextProperty = DependencyProperty.RegisterAttached("PrefixText", typeof(string), typeof(TextFieldAssist), new PropertyMetadata((object)null));

	public static readonly DependencyProperty HasClearButtonProperty = DependencyProperty.RegisterAttached("HasClearButton", typeof(bool), typeof(TextFieldAssist), new PropertyMetadata(false));

	public static readonly DependencyProperty HasLeadingIconProperty = DependencyProperty.RegisterAttached("HasLeadingIcon", typeof(bool), typeof(TextFieldAssist), new PropertyMetadata(false));

	public static readonly DependencyProperty LeadingIconProperty = DependencyProperty.RegisterAttached("LeadingIcon", typeof(PackIconKind), typeof(TextFieldAssist), new PropertyMetadata());

	public static readonly DependencyProperty LeadingIconSizeProperty = DependencyProperty.RegisterAttached("LeadingIconSize", typeof(double), typeof(TextFieldAssist), new PropertyMetadata(20.0));

	public static readonly DependencyProperty HasTrailingIconProperty = DependencyProperty.RegisterAttached("HasTrailingIcon", typeof(bool), typeof(TextFieldAssist), new PropertyMetadata(false));

	public static readonly DependencyProperty TrailingIconProperty = DependencyProperty.RegisterAttached("TrailingIcon", typeof(PackIconKind), typeof(TextFieldAssist), new PropertyMetadata());

	public static readonly DependencyProperty TrailingIconSizeProperty = DependencyProperty.RegisterAttached("TrailingIconSize", typeof(double), typeof(TextFieldAssist), new PropertyMetadata(20.0));

	public static readonly DependencyProperty CharacterCounterStyleProperty = DependencyProperty.RegisterAttached("CharacterCounterStyle", typeof(Style), typeof(TextFieldAssist), new PropertyMetadata(null));

	public static readonly DependencyProperty CharacterCounterVisibilityProperty = DependencyProperty.RegisterAttached("CharacterCounterVisibility", typeof(Visibility), typeof(TextFieldAssist), new PropertyMetadata(Visibility.Collapsed, CharacterCounterVisibilityChanged));

	internal static readonly DependencyProperty PasswordBoxCharacterCountProperty = DependencyProperty.RegisterAttached("PasswordBoxCharacterCount", typeof(int), typeof(TextFieldAssist), new PropertyMetadata(0));

	public static void SetTextBoxViewMargin(DependencyObject element, Thickness value)
	{
		element.SetValue(TextBoxViewMarginProperty, value);
	}

	public static Thickness GetTextBoxViewMargin(DependencyObject element)
	{
		return (Thickness)element.GetValue(TextBoxViewMarginProperty);
	}

	public static void SetDecorationVisibility(DependencyObject element, Visibility value)
	{
		element.SetValue(DecorationVisibilityProperty, value);
	}

	public static Visibility GetDecorationVisibility(DependencyObject element)
	{
		return (Visibility)element.GetValue(DecorationVisibilityProperty);
	}

	public static void SetUnderlineBrush(DependencyObject element, Brush value)
	{
		element.SetValue(UnderlineBrushProperty, value);
	}

	public static Brush GetUnderlineBrush(DependencyObject element)
	{
		return (Brush)element.GetValue(UnderlineBrushProperty);
	}

	public static void SetHasFilledTextField(DependencyObject element, bool value)
	{
		element.SetValue(HasFilledTextFieldProperty, value);
	}

	public static bool GetHasFilledTextField(DependencyObject element)
	{
		return (bool)element.GetValue(HasFilledTextFieldProperty);
	}

	public static void SetHasOutlinedTextField(DependencyObject element, bool value)
	{
		element.SetValue(HasOutlinedTextFieldProperty, value);
	}

	public static bool GetHasOutlinedTextField(DependencyObject element)
	{
		return (bool)element.GetValue(HasOutlinedTextFieldProperty);
	}

	public static void SetTextFieldCornerRadius(DependencyObject element, CornerRadius value)
	{
		element.SetValue(TextFieldCornerRadiusProperty, value);
	}

	public static CornerRadius GetTextFieldCornerRadius(DependencyObject element)
	{
		return (CornerRadius)element.GetValue(TextFieldCornerRadiusProperty);
	}

	public static void SetUnderlineCornerRadius(DependencyObject element, CornerRadius value)
	{
		element.SetValue(UnderlineCornerRadiusProperty, value);
	}

	public static CornerRadius GetUnderlineCornerRadius(DependencyObject element)
	{
		return (CornerRadius)element.GetValue(UnderlineCornerRadiusProperty);
	}

	public static void SetNewSpecHighlightingEnabled(DependencyObject element, bool value)
	{
		element.SetValue(NewSpecHighlightingEnabledProperty, value);
	}

	public static bool GetNewSpecHighlightingEnabled(DependencyObject element)
	{
		return (bool)element.GetValue(NewSpecHighlightingEnabledProperty);
	}

	public static void SetRippleOnFocusEnabled(DependencyObject element, bool value)
	{
		element.SetValue(RippleOnFocusEnabledProperty, value);
	}

	public static bool GetRippleOnFocusEnabled(DependencyObject element)
	{
		return (bool)element.GetValue(RippleOnFocusEnabledProperty);
	}

	public static void SetIncludeSpellingSuggestions(TextBoxBase element, bool value)
	{
		element.SetValue(IncludeSpellingSuggestionsProperty, value);
	}

	public static bool GetIncludeSpellingSuggestions(TextBoxBase element)
	{
		return (bool)element.GetValue(IncludeSpellingSuggestionsProperty);
	}

	public static void SetSuffixText(DependencyObject element, string? value)
	{
		element.SetValue(SuffixTextProperty, value);
	}

	public static string? GetSuffixText(DependencyObject element)
	{
		return (string)element.GetValue(SuffixTextProperty);
	}

	public static void SetPrefixText(DependencyObject element, string? value)
	{
		element.SetValue(PrefixTextProperty, value);
	}

	public static string? GetPrefixText(DependencyObject element)
	{
		return (string)element.GetValue(PrefixTextProperty);
	}

	public static void SetHasClearButton(DependencyObject element, bool value)
	{
		element.SetValue(HasClearButtonProperty, value);
	}

	public static bool GetHasClearButton(DependencyObject element)
	{
		return (bool)element.GetValue(HasClearButtonProperty);
	}

	public static void SetHasLeadingIcon(DependencyObject element, bool value)
	{
		element.SetValue(HasLeadingIconProperty, value);
	}

	public static bool GetHasLeadingIcon(DependencyObject element)
	{
		return (bool)element.GetValue(HasLeadingIconProperty);
	}

	public static void SetLeadingIcon(DependencyObject element, PackIconKind value)
	{
		element.SetValue(LeadingIconProperty, value);
	}

	public static PackIconKind GetLeadingIcon(DependencyObject element)
	{
		return (PackIconKind)element.GetValue(LeadingIconProperty);
	}

	public static void SetLeadingIconSize(DependencyObject element, double value)
	{
		element.SetValue(LeadingIconSizeProperty, value);
	}

	public static double GetLeadingIconSize(DependencyObject element)
	{
		return (double)element.GetValue(LeadingIconSizeProperty);
	}

	public static void SetHasTrailingIcon(DependencyObject element, bool value)
	{
		element.SetValue(HasTrailingIconProperty, value);
	}

	public static bool GetHasTrailingIcon(DependencyObject element)
	{
		return (bool)element.GetValue(HasTrailingIconProperty);
	}

	public static void SetTrailingIcon(DependencyObject element, PackIconKind value)
	{
		element.SetValue(TrailingIconProperty, value);
	}

	public static PackIconKind GetTrailingIcon(DependencyObject element)
	{
		return (PackIconKind)element.GetValue(TrailingIconProperty);
	}

	public static void SetTrailingIconSize(DependencyObject element, double value)
	{
		element.SetValue(TrailingIconSizeProperty, value);
	}

	public static double GetTrailingIconSize(DependencyObject element)
	{
		return (double)element.GetValue(TrailingIconSizeProperty);
	}

	public static Style GetCharacterCounterStyle(DependencyObject obj)
	{
		return (Style)obj.GetValue(CharacterCounterStyleProperty);
	}

	public static void SetCharacterCounterStyle(DependencyObject obj, Style value)
	{
		obj.SetValue(CharacterCounterStyleProperty, value);
	}

	public static Visibility GetCharacterCounterVisibility(DependencyObject obj)
	{
		return (Visibility)obj.GetValue(CharacterCounterVisibilityProperty);
	}

	public static void SetCharacterCounterVisibility(DependencyObject obj, Visibility value)
	{
		obj.SetValue(CharacterCounterVisibilityProperty, value);
	}

	private static void CharacterCounterVisibilityChanged(DependencyObject element, DependencyPropertyChangedEventArgs e)
	{
		if (element is PasswordBox passwordBox)
		{
			passwordBox.PasswordChanged -= PasswordBoxOnPasswordChanged;
			if (object.Equals(Visibility.Visible, e.NewValue))
			{
				SetPasswordBoxCharacterCount(passwordBox, passwordBox.SecurePassword.Length);
				passwordBox.PasswordChanged += PasswordBoxOnPasswordChanged;
			}
		}
	}

	private static void PasswordBoxOnPasswordChanged(object sender, RoutedEventArgs e)
	{
		PasswordBox passwordBox = (PasswordBox)sender;
		SetPasswordBoxCharacterCount(passwordBox, passwordBox.SecurePassword.Length);
	}

	internal static void SetPasswordBoxCharacterCount(DependencyObject element, int value)
	{
		element.SetValue(PasswordBoxCharacterCountProperty, value);
	}

	internal static int GetPasswordBoxCharacterCount(DependencyObject element)
	{
		return (int)element.GetValue(PasswordBoxCharacterCountProperty);
	}

	private static void IncludeSpellingSuggestionsChanged(DependencyObject element, DependencyPropertyChangedEventArgs e)
	{
		if (element is TextBoxBase textBoxBase)
		{
			if ((bool)e.NewValue)
			{
				textBoxBase.ContextMenuOpening += TextBoxOnContextMenuOpening;
				textBoxBase.ContextMenuClosing += TextBoxOnContextMenuClosing;
			}
			else
			{
				textBoxBase.ContextMenuOpening -= TextBoxOnContextMenuOpening;
				textBoxBase.ContextMenuClosing -= TextBoxOnContextMenuClosing;
			}
		}
	}

	private static void TextBoxOnContextMenuOpening(object sender, ContextMenuEventArgs e)
	{
		TextBoxBase textBoxBase = sender as TextBoxBase;
		ContextMenu contextMenu = textBoxBase?.ContextMenu;
		if (contextMenu == null)
		{
			return;
		}
		RemoveSpellingSuggestions(contextMenu);
		if (!SpellCheck.GetIsEnabled(textBoxBase))
		{
			return;
		}
		SpellingError spellingError = GetSpellingError(textBoxBase);
		if (spellingError == null)
		{
			return;
		}
		Style style = contextMenu.TryFindResource(Spelling.SuggestionMenuItemStyleKey) as Style;
		int insertIndex = 0;
		bool flag = false;
		foreach (string suggestion in spellingError.Suggestions)
		{
			flag = true;
			MenuItem insertItem = new MenuItem
			{
				CommandTarget = textBoxBase,
				Command = EditingCommands.CorrectSpellingError,
				CommandParameter = suggestion,
				Style = style,
				Tag = typeof(Spelling)
			};
			contextMenu.Items.Insert(insertIndex++, insertItem);
		}
		if (!flag)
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
		contextMenu.Items.Insert(insertIndex++, new MenuItem
		{
			Command = EditingCommands.IgnoreSpellingError,
			CommandTarget = textBoxBase,
			Style = (contextMenu.TryFindResource(Spelling.IgnoreAllMenuItemStyleKey) as Style),
			Tag = typeof(Spelling)
		});
		contextMenu.Items.Insert(insertIndex, new Separator
		{
			Style = (contextMenu.TryFindResource(Spelling.SeparatorStyleKey) as Style),
			Tag = typeof(Spelling)
		});
	}

	private static SpellingError? GetSpellingError(TextBoxBase? textBoxBase)
	{
		if (textBoxBase is TextBox textBox)
		{
			return textBox.GetSpellingError(textBox.CaretIndex);
		}
		if (textBoxBase is RichTextBox richTextBox)
		{
			return richTextBox.GetSpellingError(richTextBox.CaretPosition);
		}
		return null;
	}

	private static void TextBoxOnContextMenuClosing(object sender, ContextMenuEventArgs e)
	{
		ContextMenu contextMenu = (sender as TextBoxBase)?.ContextMenu;
		if (contextMenu != null)
		{
			RemoveSpellingSuggestions(contextMenu);
		}
	}

	private static void RemoveSpellingSuggestions(ContextMenu menu)
	{
		foreach (FrameworkElement item in (from item in menu.Items.OfType<FrameworkElement>()
			where item.Tag == typeof(Spelling)
			select item).ToList())
		{
			menu.Items.Remove(item);
		}
	}

	private static void ApplyTextBoxViewMargin(Control textBox, Thickness margin)
	{
		if (margin.Equals(new Thickness(double.NegativeInfinity)) || textBox.Template == null)
		{
			return;
		}
		if (textBox is ComboBox && textBox.Template.FindName("PART_EditableTextBox", textBox) is TextBox textBox2)
		{
			textBox = textBox2;
			if (textBox.Template == null)
			{
				return;
			}
			textBox.ApplyTemplate();
		}
		if (textBox.Template.FindName("PART_ContentHost", textBox) is ScrollViewer { Content: FrameworkElement content })
		{
			content.Margin = margin;
		}
	}

	private static void TextBoxViewMarginPropertyChangedCallback(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs)
	{
		if (dependencyObject is Control control)
		{
			if (control.IsLoaded)
			{
				ApplyTextBoxViewMargin(control, (Thickness)dependencyPropertyChangedEventArgs.NewValue);
			}
			control.Loaded += (object sender, RoutedEventArgs args) =>
			{
				Control control2 = (Control)sender;
				ApplyTextBoxViewMargin(control2, GetTextBoxViewMargin(control2));
			};
		}
	}
}
