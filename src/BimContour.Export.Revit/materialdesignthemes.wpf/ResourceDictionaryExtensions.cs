using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;
using MaterialDesignColors;
using MaterialDesignColors.ColorManipulation;

namespace MaterialDesignThemes.Wpf;

internal static class ResourceDictionaryExtensions
{
	private class ThemeManager(ResourceDictionary resourceDictionary) : IThemeManager
	{
		private readonly ResourceDictionary _resourceDictionary = resourceDictionary ?? throw new ArgumentNullException("resourceDictionary");

		public event EventHandler<ThemeChangedEventArgs>? ThemeChanged;

		public void OnThemeChange(Theme oldTheme, Theme newTheme)
		{
			ThemeChanged?.Invoke(this, new ThemeChangedEventArgs(_resourceDictionary, oldTheme, newTheme));
		}
	}

	private const string CurrentThemeKey = "MaterialDesignThemes.CurrentThemeKey";

	private const string ThemeManagerKey = "MaterialDesignThemes.ThemeManagerKey";

	public static void SetTheme(this ResourceDictionary resourceDictionary, Theme theme)
	{
		if (resourceDictionary == null)
		{
			throw new ArgumentNullException("resourceDictionary");
		}
		if (theme == null)
		{
			throw new ArgumentNullException("theme");
		}
		Color light = theme.PrimaryLight.Color;
		Color mid = theme.PrimaryMid.Color;
		Color dark = theme.PrimaryDark.Color;
		Color light2 = theme.SecondaryLight.Color;
		Color mid2 = theme.SecondaryMid.Color;
		Color dark2 = theme.SecondaryDark.Color;
		ColorAdjustment colorAdjustment = theme.ColorAdjustment;
		if (colorAdjustment != null)
		{
			if (colorAdjustment.Colors.HasFlag(ColorSelection.Primary))
			{
				AdjustColors(theme.Background, colorAdjustment, ref light, ref mid, ref dark);
			}
			if (colorAdjustment.Colors.HasFlag(ColorSelection.Secondary))
			{
				AdjustColors(theme.Background, colorAdjustment, ref light2, ref mid2, ref dark2);
			}
		}
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.Primary.Light", light);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.Primary.Light.Foreground", theme.PrimaryLight.ForegroundColor ?? light.ContrastingForegroundColor());
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.Primary", mid);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.Primary.Foreground", theme.PrimaryMid.ForegroundColor ?? mid.ContrastingForegroundColor());
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.Primary.Dark", dark);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.Primary.Dark.Foreground", theme.PrimaryDark.ForegroundColor ?? dark.ContrastingForegroundColor());
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.Secondary.Light", light2);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.Secondary.Light.Foreground", theme.SecondaryLight.ForegroundColor ?? light2.ContrastingForegroundColor());
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.Secondary", mid2);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.Secondary.Foreground", theme.SecondaryMid.ForegroundColor ?? mid2.ContrastingForegroundColor());
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.Secondary.Dark", dark2);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.Secondary.Dark.Foreground", theme.SecondaryDark.ForegroundColor ?? dark2.ContrastingForegroundColor());
		ApplyThemeColors(resourceDictionary, theme);
		ThemeManager themeManager = resourceDictionary.GetThemeManager() as ThemeManager;
		if (themeManager == null)
		{
			themeManager = (ThemeManager)(resourceDictionary["MaterialDesignThemes.ThemeManagerKey"] = new ThemeManager(resourceDictionary));
		}
		Theme theme2 = resourceDictionary.GetTheme();
		resourceDictionary["MaterialDesignThemes.CurrentThemeKey"] = theme;
		themeManager.OnThemeChange(theme2, theme);
	}

	private static void ApplyThemeColors(ResourceDictionary resourceDictionary, Theme theme)
	{
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.Background", theme.Background);
		resourceDictionary.SetSolidColorBrush("MaterialDesignPaper", theme.Background);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.Foreground", theme.Foreground);
		resourceDictionary.SetSolidColorBrush("MaterialDesignBody", theme.Foreground);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.ForegroundLight", theme.ForegroundLight);
		resourceDictionary.SetSolidColorBrush("MaterialDesignBodyLight", theme.ForegroundLight);
		resourceDictionary.SetSolidColorBrush("MaterialDesignCheckBoxOff", theme.ForegroundLight);
		resourceDictionary.SetSolidColorBrush("MaterialDesignTextBoxBorder", theme.ForegroundLight);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.ValidationError", theme.ValidationError);
		resourceDictionary.SetSolidColorBrush("MaterialDesignValidationErrorBrush", theme.ValidationError);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.Badged.DarkBackground", theme.Badgeds.DarkBackground);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.Badged.DarkForeground", theme.Badgeds.DarkForeground);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.Badged.LightBackground", theme.Badgeds.LightBackground);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.Badged.LightForeground", theme.Badgeds.LightForeground);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.Button.FlatClick", theme.Buttons.FlatClick);
		resourceDictionary.SetSolidColorBrush("MaterialDesignFlatButtonClick", theme.Buttons.FlatClick);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.Button.Ripple", theme.Buttons.Ripple);
		resourceDictionary.SetSolidColorBrush("MaterialDesignFlatButtonRipple", theme.Buttons.Ripple);
		resourceDictionary.SetSolidColorBrush("MaterialDesignSnackbarRipple", theme.Buttons.Ripple);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.Button.FlatRipple", theme.Buttons.FlatRipple);
		resourceDictionary.SetSolidColorBrush("MaterialDesignFlatButtonRipple", theme.Buttons.FlatRipple);
		resourceDictionary.SetSolidColorBrush("MaterialDesignSnackbarRipple", theme.Buttons.FlatRipple);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.SnackBar.Ripple", theme.SnackBars.Ripple);
		resourceDictionary.SetSolidColorBrush("MaterialDesignFlatButtonRipple", theme.SnackBars.Ripple);
		resourceDictionary.SetSolidColorBrush("MaterialDesignSnackbarRipple", theme.SnackBars.Ripple);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.SnackBar.Background", theme.SnackBars.Background);
		resourceDictionary.SetSolidColorBrush("MaterialDesignSnackbarBackground", theme.SnackBars.Background);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.SnackBar.MouseOver", theme.SnackBars.MouseOver);
		resourceDictionary.SetSolidColorBrush("MaterialDesignSnackbarMouseOver", theme.SnackBars.MouseOver);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.Card.Background", theme.Cards.Background);
		resourceDictionary.SetSolidColorBrush("MaterialDesignBackground", theme.Cards.Background);
		resourceDictionary.SetSolidColorBrush("MaterialDesignCardBackground", theme.Cards.Background);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.CheckBox.Disabled", theme.CheckBoxes.Disabled);
		resourceDictionary.SetSolidColorBrush("MaterialDesignCheckBoxDisabled", theme.CheckBoxes.Disabled);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.CheckBox.UncheckedBorder", theme.CheckBoxes.UncheckedBorder);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.CheckBox.Off", theme.CheckBoxes.Off);
		resourceDictionary.SetSolidColorBrush("MaterialDesignBodyLight", theme.CheckBoxes.Off);
		resourceDictionary.SetSolidColorBrush("MaterialDesignCheckBoxOff", theme.CheckBoxes.Off);
		resourceDictionary.SetSolidColorBrush("MaterialDesignTextBoxBorder", theme.CheckBoxes.Off);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.Chip.Background", theme.Chips.Background);
		resourceDictionary.SetSolidColorBrush("MaterialDesignChipBackground", theme.Chips.Background);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.Chip.OutlineBorder", theme.Chips.OutlineBorder);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.ColorZone.DarkBackground", theme.ColorZones.DarkBackground);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.ColorZone.DarkForeground", theme.ColorZones.DarkForeground);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.ColorZone.LightBackground", theme.ColorZones.LightBackground);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.ColorZone.LightForeground", theme.ColorZones.LightForeground);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.ComboBox.Disabled", theme.ComboBoxes.Disabled);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.ComboBox.FilledBackground", theme.ComboBoxes.FilledBackground);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.ComboBox.HoverBackground", theme.ComboBoxes.HoverBackground);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.ComboBox.OutlineInactiveBorder", theme.ComboBoxes.OutlineInactiveBorder);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.ComboBox.Popup.DarkBackground", theme.ComboBoxes.Popups.DarkBackground);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.ComboBox.Popup.DarkForeground", theme.ComboBoxes.Popups.DarkForeground);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.ComboBox.Popup.LightBackground", theme.ComboBoxes.Popups.LightBackground);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.ComboBox.Popup.LightForeground", theme.ComboBoxes.Popups.LightForeground);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.DataGrid.Border", theme.DataGrids.Border);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.DataGrid.ButtonPressed", theme.DataGrids.ButtonPressed);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.DataGrid.ComboBoxHover", theme.DataGrids.ComboBoxHover);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.DataGrid.ComboBoxSelected", theme.DataGrids.ComboBoxSelected);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.DataGrid.PopupBorder", theme.DataGrids.PopupBorder);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.DataGrid.RowHoverBackground", theme.DataGrids.RowHoverBackground);
		resourceDictionary.SetSolidColorBrush("MaterialDesignDataGridRowHoverBackground", theme.DataGrids.RowHoverBackground);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.DataGrid.Selected", theme.DataGrids.Selected);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.DataGrid.ColumnHeaderForeground", theme.DataGrids.ColumnHeaderForeground);
		resourceDictionary.SetSolidColorBrush("MaterialDesignColumnHeader", theme.DataGrids.ColumnHeaderForeground);
		resourceDictionary.SetSolidColorBrush("MaterialDesignTextAreaBorder", theme.DataGrids.ColumnHeaderForeground);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.TextBox.Border", theme.TextBoxes.Border);
		resourceDictionary.SetSolidColorBrush("MaterialDesignBodyLight", theme.TextBoxes.Border);
		resourceDictionary.SetSolidColorBrush("MaterialDesignCheckBoxOff", theme.TextBoxes.Border);
		resourceDictionary.SetSolidColorBrush("MaterialDesignTextBoxBorder", theme.TextBoxes.Border);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.TextBox.OutlineBorder", theme.TextBoxes.OutlineBorder);
		resourceDictionary.SetSolidColorBrush("MaterialDesignColumnHeader", theme.TextBoxes.OutlineBorder);
		resourceDictionary.SetSolidColorBrush("MaterialDesignTextAreaBorder", theme.TextBoxes.OutlineBorder);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.TextBox.DisabledBackground", theme.TextBoxes.DisabledBackground);
		resourceDictionary.SetSolidColorBrush("MaterialDesignTextFieldBoxDisabledBackground", theme.TextBoxes.DisabledBackground);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.TextBox.FilledBackground", theme.TextBoxes.FilledBackground);
		resourceDictionary.SetSolidColorBrush("MaterialDesignTextFieldBoxBackground", theme.TextBoxes.FilledBackground);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.TextBox.HoverBackground", theme.TextBoxes.HoverBackground);
		resourceDictionary.SetSolidColorBrush("MaterialDesignTextFieldBoxHoverBackground", theme.TextBoxes.HoverBackground);
		resourceDictionary.SetSolidColorBrush("MaterialDesignDivider", theme.TextBoxes.HoverBackground);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.TextBox.OutlineInactiveBorder", theme.TextBoxes.OutlineInactiveBorder);
		resourceDictionary.SetSolidColorBrush("MaterialDesignTextAreaInactiveBorder", theme.TextBoxes.OutlineInactiveBorder);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.GridSplitter.Background", theme.GridSplitters.Background);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.GridSplitter.PreviewBackground", theme.GridSplitters.PreviewBackground);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.Header.Foreground", theme.Headers.Foreground);
		resourceDictionary.SetSolidColorBrush("MaterialDesignColumnHeader", theme.Headers.Foreground);
		resourceDictionary.SetSolidColorBrush("MaterialDesignTextAreaBorder", theme.Headers.Foreground);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.ListBoxItem.Border", theme.ListBoxItems.Border);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.ListBoxItem.Selected", theme.ListBoxItems.Selected);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.ListView.Hover", theme.ListViews.Hover);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.ListView.Selected", theme.ListViews.Selected);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.ListView.Separator", theme.ListViews.Separator);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.RadioButton.Border", theme.RadioButtons.Border);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.RadioButton.Checked", theme.RadioButtons.Checked);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.RadioButton.Disabled", theme.RadioButtons.Disabled);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.RadioButton.Outline", theme.RadioButtons.Outline);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.RadioButton.Chip.CheckedBackground", theme.RadioButtons.Chips.CheckedBackground);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.ScrollBar.ActiveBackground", theme.ScrollBars.ActiveBackground);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.ScrollBar.Foreground", theme.ScrollBars.Foreground);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.ScrollBar.RepeatButtonBackground", theme.ScrollBars.RepeatButtonBackground);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.Separator.Background", theme.Separators.Background);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.TabControl.Divider", theme.TabControls.Divider);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.ToolBar.Background", theme.ToolBars.Background);
		resourceDictionary.SetSolidColorBrush("MaterialDesignToolBarBackground", theme.ToolBars.Background);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.ToolBar.Separator", theme.ToolBars.Separator);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.ToolBar.Thumb.Foreground", theme.ToolBars.Thumbs.Foreground);
		resourceDictionary.SetSolidColorBrush("MaterialDesignTextFieldBoxHoverBackground", theme.ToolBars.Thumbs.Foreground);
		resourceDictionary.SetSolidColorBrush("MaterialDesignDivider", theme.ToolBars.Thumbs.Foreground);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.ToolBar.Item.Background", theme.ToolBars.Items.Background);
		resourceDictionary.SetSolidColorBrush("MaterialDesignToolBackground", theme.ToolBars.Items.Background);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.ToolBar.Item.Foreground", theme.ToolBars.Items.Foreground);
		resourceDictionary.SetSolidColorBrush("MaterialDesignToolForeground", theme.ToolBars.Items.Foreground);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.ToolBar.Overflow.Border", theme.ToolBars.Overflows.Border);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.ToggleButton.Background", theme.ToggleButtons.Background);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.ToggleButton.Foreground", theme.ToggleButtons.Foreground);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.ToggleButton.Switch.TrackOffBackground", theme.ToggleButtons.Switches.TrackOffBackground);
		resourceDictionary.SetSolidColorBrush("MaterialDesign.Brush.ToolTip.Background", theme.ToolTips.Background);
		resourceDictionary.SetSolidColorBrush("MaterialDesignToolTipBackground", theme.ToolTips.Background);
	}

	public static void SetObsoleteBrushes(this ResourceDictionary resourceDictionary, Theme theme)
	{
		if (resourceDictionary == null)
		{
			throw new ArgumentNullException("resourceDictionary");
		}
		if (theme == null)
		{
			throw new ArgumentNullException("theme");
		}
		foreach (object key in resourceDictionary.Keys)
		{
			if (resourceDictionary[key] is MaterialDesignColors.StaticResourceExtension staticResourceExtension)
			{
				resourceDictionary[key] = new MaterialDesignColors.StaticResourceExtension(staticResourceExtension.ResourceKey);
			}
		}
	}

	public static Theme GetTheme(this ResourceDictionary resourceDictionary)
	{
		if (resourceDictionary == null)
		{
			throw new ArgumentNullException("resourceDictionary");
		}
		if (resourceDictionary["MaterialDesignThemes.CurrentThemeKey"] is Theme result)
		{
			return result;
		}
		Theme theme = new Theme();
		theme.PrimaryLight = new ColorPair(GetColor(resourceDictionary, "MaterialDesign.Brush.Primary.Light"), GetColor(resourceDictionary, "MaterialDesign.Brush.Primary.Light.Foreground"));
		theme.PrimaryMid = new ColorPair(GetColor(resourceDictionary, "MaterialDesign.Brush.Primary"), GetColor(resourceDictionary, "MaterialDesign.Brush.Primary.Foreground"));
		theme.PrimaryDark = new ColorPair(GetColor(resourceDictionary, "MaterialDesign.Brush.Primary.Dark"), GetColor(resourceDictionary, "MaterialDesign.Brush.Primary.Dark.Foreground"));
		theme.SecondaryLight = new ColorPair(GetColor(resourceDictionary, "MaterialDesign.Brush.Secondary.Light"), GetColor(resourceDictionary, "MaterialDesign.Brush.Secondary.Light.Foreground"));
		theme.SecondaryMid = new ColorPair(GetColor(resourceDictionary, "MaterialDesign.Brush.Secondary"), GetColor(resourceDictionary, "MaterialDesign.Brush.Secondary.Foreground"));
		theme.SecondaryDark = new ColorPair(GetColor(resourceDictionary, "MaterialDesign.Brush.Secondary.Dark"), GetColor(resourceDictionary, "MaterialDesign.Brush.Secondary.Dark.Foreground"));
		Theme theme2 = theme;
		LoadThemeColors(resourceDictionary, theme2);
		return theme2;
	}

	private static void LoadThemeColors(ResourceDictionary resourceDictionary, Theme theme)
	{
		theme.Background = GetColor(resourceDictionary, "MaterialDesign.Brush.Background", "MaterialDesignPaper");
		theme.Foreground = GetColor(resourceDictionary, "MaterialDesign.Brush.Foreground", "MaterialDesignBody");
		theme.ForegroundLight = GetColor(resourceDictionary, "MaterialDesign.Brush.ForegroundLight", "MaterialDesignBodyLight", "MaterialDesignCheckBoxOff", "MaterialDesignTextBoxBorder");
		theme.ValidationError = GetColor(resourceDictionary, "MaterialDesign.Brush.ValidationError", "MaterialDesignValidationErrorBrush");
		theme.Badgeds.DarkBackground = GetColor(resourceDictionary, "MaterialDesign.Brush.Badged.DarkBackground");
		theme.Badgeds.DarkForeground = GetColor(resourceDictionary, "MaterialDesign.Brush.Badged.DarkForeground");
		theme.Badgeds.LightBackground = GetColor(resourceDictionary, "MaterialDesign.Brush.Badged.LightBackground");
		theme.Badgeds.LightForeground = GetColor(resourceDictionary, "MaterialDesign.Brush.Badged.LightForeground");
		theme.Buttons.FlatClick = GetColor(resourceDictionary, "MaterialDesign.Brush.Button.FlatClick", "MaterialDesignFlatButtonClick");
		theme.Buttons.Ripple = GetColor(resourceDictionary, "MaterialDesign.Brush.Button.Ripple", "MaterialDesignFlatButtonRipple", "MaterialDesignSnackbarRipple");
		theme.Buttons.FlatRipple = GetColor(resourceDictionary, "MaterialDesign.Brush.Button.FlatRipple", "MaterialDesignFlatButtonRipple", "MaterialDesignSnackbarRipple");
		theme.SnackBars.Ripple = GetColor(resourceDictionary, "MaterialDesign.Brush.SnackBar.Ripple", "MaterialDesignFlatButtonRipple", "MaterialDesignSnackbarRipple");
		theme.SnackBars.Background = GetColor(resourceDictionary, "MaterialDesign.Brush.SnackBar.Background", "MaterialDesignSnackbarBackground");
		theme.SnackBars.MouseOver = GetColor(resourceDictionary, "MaterialDesign.Brush.SnackBar.MouseOver", "MaterialDesignSnackbarMouseOver");
		theme.Cards.Background = GetColor(resourceDictionary, "MaterialDesign.Brush.Card.Background", "MaterialDesignBackground", "MaterialDesignCardBackground");
		theme.CheckBoxes.Disabled = GetColor(resourceDictionary, "MaterialDesign.Brush.CheckBox.Disabled", "MaterialDesignCheckBoxDisabled");
		theme.CheckBoxes.UncheckedBorder = GetColor(resourceDictionary, "MaterialDesign.Brush.CheckBox.UncheckedBorder");
		theme.CheckBoxes.Off = GetColor(resourceDictionary, "MaterialDesign.Brush.CheckBox.Off", "MaterialDesignBodyLight", "MaterialDesignCheckBoxOff", "MaterialDesignTextBoxBorder");
		theme.Chips.Background = GetColor(resourceDictionary, "MaterialDesign.Brush.Chip.Background", "MaterialDesignChipBackground");
		theme.Chips.OutlineBorder = GetColor(resourceDictionary, "MaterialDesign.Brush.Chip.OutlineBorder");
		theme.ColorZones.DarkBackground = GetColor(resourceDictionary, "MaterialDesign.Brush.ColorZone.DarkBackground");
		theme.ColorZones.DarkForeground = GetColor(resourceDictionary, "MaterialDesign.Brush.ColorZone.DarkForeground");
		theme.ColorZones.LightBackground = GetColor(resourceDictionary, "MaterialDesign.Brush.ColorZone.LightBackground");
		theme.ColorZones.LightForeground = GetColor(resourceDictionary, "MaterialDesign.Brush.ColorZone.LightForeground");
		theme.ComboBoxes.Disabled = GetColor(resourceDictionary, "MaterialDesign.Brush.ComboBox.Disabled");
		theme.ComboBoxes.FilledBackground = GetColor(resourceDictionary, "MaterialDesign.Brush.ComboBox.FilledBackground");
		theme.ComboBoxes.HoverBackground = GetColor(resourceDictionary, "MaterialDesign.Brush.ComboBox.HoverBackground");
		theme.ComboBoxes.OutlineInactiveBorder = GetColor(resourceDictionary, "MaterialDesign.Brush.ComboBox.OutlineInactiveBorder");
		theme.ComboBoxes.Popups.DarkBackground = GetColor(resourceDictionary, "MaterialDesign.Brush.ComboBox.Popup.DarkBackground");
		theme.ComboBoxes.Popups.DarkForeground = GetColor(resourceDictionary, "MaterialDesign.Brush.ComboBox.Popup.DarkForeground");
		theme.ComboBoxes.Popups.LightBackground = GetColor(resourceDictionary, "MaterialDesign.Brush.ComboBox.Popup.LightBackground");
		theme.ComboBoxes.Popups.LightForeground = GetColor(resourceDictionary, "MaterialDesign.Brush.ComboBox.Popup.LightForeground");
		theme.DataGrids.Border = GetColor(resourceDictionary, "MaterialDesign.Brush.DataGrid.Border");
		theme.DataGrids.ButtonPressed = GetColor(resourceDictionary, "MaterialDesign.Brush.DataGrid.ButtonPressed");
		theme.DataGrids.ComboBoxHover = GetColor(resourceDictionary, "MaterialDesign.Brush.DataGrid.ComboBoxHover");
		theme.DataGrids.ComboBoxSelected = GetColor(resourceDictionary, "MaterialDesign.Brush.DataGrid.ComboBoxSelected");
		theme.DataGrids.PopupBorder = GetColor(resourceDictionary, "MaterialDesign.Brush.DataGrid.PopupBorder");
		theme.DataGrids.RowHoverBackground = GetColor(resourceDictionary, "MaterialDesign.Brush.DataGrid.RowHoverBackground", "MaterialDesignDataGridRowHoverBackground");
		theme.DataGrids.Selected = GetColor(resourceDictionary, "MaterialDesign.Brush.DataGrid.Selected");
		theme.DataGrids.ColumnHeaderForeground = GetColor(resourceDictionary, "MaterialDesign.Brush.DataGrid.ColumnHeaderForeground", "MaterialDesignColumnHeader", "MaterialDesignTextAreaBorder");
		theme.TextBoxes.Border = GetColor(resourceDictionary, "MaterialDesign.Brush.TextBox.Border", "MaterialDesignBodyLight", "MaterialDesignCheckBoxOff", "MaterialDesignTextBoxBorder");
		theme.TextBoxes.OutlineBorder = GetColor(resourceDictionary, "MaterialDesign.Brush.TextBox.OutlineBorder", "MaterialDesignColumnHeader", "MaterialDesignTextAreaBorder");
		theme.TextBoxes.DisabledBackground = GetColor(resourceDictionary, "MaterialDesign.Brush.TextBox.DisabledBackground", "MaterialDesignTextFieldBoxDisabledBackground");
		theme.TextBoxes.FilledBackground = GetColor(resourceDictionary, "MaterialDesign.Brush.TextBox.FilledBackground", "MaterialDesignTextFieldBoxBackground");
		theme.TextBoxes.HoverBackground = GetColor(resourceDictionary, "MaterialDesign.Brush.TextBox.HoverBackground", "MaterialDesignTextFieldBoxHoverBackground", "MaterialDesignDivider");
		theme.TextBoxes.OutlineInactiveBorder = GetColor(resourceDictionary, "MaterialDesign.Brush.TextBox.OutlineInactiveBorder", "MaterialDesignTextAreaInactiveBorder");
		theme.GridSplitters.Background = GetColor(resourceDictionary, "MaterialDesign.Brush.GridSplitter.Background");
		theme.GridSplitters.PreviewBackground = GetColor(resourceDictionary, "MaterialDesign.Brush.GridSplitter.PreviewBackground");
		theme.Headers.Foreground = GetColor(resourceDictionary, "MaterialDesign.Brush.Header.Foreground", "MaterialDesignColumnHeader", "MaterialDesignTextAreaBorder");
		theme.ListBoxItems.Border = GetColor(resourceDictionary, "MaterialDesign.Brush.ListBoxItem.Border");
		theme.ListBoxItems.Selected = GetColor(resourceDictionary, "MaterialDesign.Brush.ListBoxItem.Selected");
		theme.ListViews.Hover = GetColor(resourceDictionary, "MaterialDesign.Brush.ListView.Hover");
		theme.ListViews.Selected = GetColor(resourceDictionary, "MaterialDesign.Brush.ListView.Selected");
		theme.ListViews.Separator = GetColor(resourceDictionary, "MaterialDesign.Brush.ListView.Separator");
		theme.RadioButtons.Border = GetColor(resourceDictionary, "MaterialDesign.Brush.RadioButton.Border");
		theme.RadioButtons.Checked = GetColor(resourceDictionary, "MaterialDesign.Brush.RadioButton.Checked");
		theme.RadioButtons.Disabled = GetColor(resourceDictionary, "MaterialDesign.Brush.RadioButton.Disabled");
		theme.RadioButtons.Outline = GetColor(resourceDictionary, "MaterialDesign.Brush.RadioButton.Outline");
		theme.RadioButtons.Chips.CheckedBackground = GetColor(resourceDictionary, "MaterialDesign.Brush.RadioButton.Chip.CheckedBackground");
		theme.ScrollBars.ActiveBackground = GetColor(resourceDictionary, "MaterialDesign.Brush.ScrollBar.ActiveBackground");
		theme.ScrollBars.Foreground = GetColor(resourceDictionary, "MaterialDesign.Brush.ScrollBar.Foreground");
		theme.ScrollBars.RepeatButtonBackground = GetColor(resourceDictionary, "MaterialDesign.Brush.ScrollBar.RepeatButtonBackground");
		theme.Separators.Background = GetColor(resourceDictionary, "MaterialDesign.Brush.Separator.Background");
		theme.TabControls.Divider = GetColor(resourceDictionary, "MaterialDesign.Brush.TabControl.Divider");
		theme.ToolBars.Background = GetColor(resourceDictionary, "MaterialDesign.Brush.ToolBar.Background", "MaterialDesignToolBarBackground");
		theme.ToolBars.Separator = GetColor(resourceDictionary, "MaterialDesign.Brush.ToolBar.Separator");
		theme.ToolBars.Thumbs.Foreground = GetColor(resourceDictionary, "MaterialDesign.Brush.ToolBar.Thumb.Foreground", "MaterialDesignTextFieldBoxHoverBackground", "MaterialDesignDivider");
		theme.ToolBars.Items.Background = GetColor(resourceDictionary, "MaterialDesign.Brush.ToolBar.Item.Background", "MaterialDesignToolBackground");
		theme.ToolBars.Items.Foreground = GetColor(resourceDictionary, "MaterialDesign.Brush.ToolBar.Item.Foreground", "MaterialDesignToolForeground");
		theme.ToolBars.Overflows.Border = GetColor(resourceDictionary, "MaterialDesign.Brush.ToolBar.Overflow.Border");
		theme.ToggleButtons.Background = GetColor(resourceDictionary, "MaterialDesign.Brush.ToggleButton.Background");
		theme.ToggleButtons.Foreground = GetColor(resourceDictionary, "MaterialDesign.Brush.ToggleButton.Foreground");
		theme.ToggleButtons.Switches.TrackOffBackground = GetColor(resourceDictionary, "MaterialDesign.Brush.ToggleButton.Switch.TrackOffBackground");
		theme.ToolTips.Background = GetColor(resourceDictionary, "MaterialDesign.Brush.ToolTip.Background", "MaterialDesignToolTipBackground");
	}

	private static Color GetColor(ResourceDictionary resourceDictionary, params string[] keys)
	{
		foreach (string key in keys)
		{
			if (TryGetColor(resourceDictionary, key, out var color))
			{
				return color;
			}
		}
		throw new InvalidOperationException("Could not locate required resource with key(s) '" + string.Join(", ", keys) + "'");
	}

	private static bool TryGetColor(ResourceDictionary resourceDictionary, string key, out Color color)
	{
		if (resourceDictionary[key] is SolidColorBrush solidColorBrush)
		{
			color = solidColorBrush.Color;
			return true;
		}
		color = default;
		return false;
	}

	public static IThemeManager? GetThemeManager(this ResourceDictionary resourceDictionary)
	{
		if (resourceDictionary == null)
		{
			throw new ArgumentNullException("resourceDictionary");
		}
		return resourceDictionary["MaterialDesignThemes.ThemeManagerKey"] as IThemeManager;
	}

	internal static void SetSolidColorBrush(this ResourceDictionary sourceDictionary, string name, Color value)
	{
		if (sourceDictionary == null)
		{
			throw new ArgumentNullException("sourceDictionary");
		}
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		if (sourceDictionary[name] is SolidColorBrush solidColorBrush)
		{
			if (solidColorBrush.Color == value)
			{
				return;
			}
			if (!solidColorBrush.IsFrozen)
			{
				ColorAnimation animation = new ColorAnimation
				{
					From = solidColorBrush.Color,
					To = value,
					Duration = new Duration(TimeSpan.FromMilliseconds(300.0))
				};
				solidColorBrush.BeginAnimation(SolidColorBrush.ColorProperty, animation);
				return;
			}
		}
		SolidColorBrush solidColorBrush2 = new SolidColorBrush(value);
		solidColorBrush2.Freeze();
		sourceDictionary[name] = solidColorBrush2;
	}

	private static void AdjustColors(Color background, ColorAdjustment colorAdjustment, ref Color light, ref Color mid, ref Color dark)
	{
		double offset;
		switch (colorAdjustment.Contrast)
		{
		case Contrast.Low:
			if (background.IsLightColor())
			{
				dark = dark.EnsureContrastRatio(background, colorAdjustment.DesiredContrastRatio, out offset);
				if (Math.Abs(offset) > 0.0)
				{
					mid = mid.ShiftLightness(offset);
					light = light.ShiftLightness(offset);
				}
			}
			else
			{
				light = light.EnsureContrastRatio(background, colorAdjustment.DesiredContrastRatio, out offset);
				if (Math.Abs(offset) > 0.0)
				{
					mid = mid.ShiftLightness(offset);
					dark = dark.ShiftLightness(offset);
				}
			}
			break;
		case Contrast.Medium:
			mid = mid.EnsureContrastRatio(background, colorAdjustment.DesiredContrastRatio, out offset);
			if (Math.Abs(offset) > 0.0)
			{
				dark = dark.ShiftLightness(offset);
				light = light.ShiftLightness(offset);
			}
			break;
		case Contrast.High:
			if (background.IsLightColor())
			{
				light = light.EnsureContrastRatio(background, colorAdjustment.DesiredContrastRatio, out offset);
				if (Math.Abs(offset) > 0.0)
				{
					mid = mid.ShiftLightness(offset);
					dark = dark.ShiftLightness(offset);
				}
			}
			else
			{
				dark = dark.EnsureContrastRatio(background, colorAdjustment.DesiredContrastRatio, out offset);
				if (Math.Abs(offset) > 0.0)
				{
					light = light.ShiftLightness(offset);
					mid = mid.ShiftLightness(offset);
				}
			}
			break;
		}
	}
}
