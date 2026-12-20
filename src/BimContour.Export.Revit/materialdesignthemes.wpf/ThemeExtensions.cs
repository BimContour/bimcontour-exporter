using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Media;
using MaterialDesignColors;
using MaterialDesignColors.ColorManipulation;
using MaterialDesignThemes.Wpf.Themes.Internal;

namespace MaterialDesignThemes.Wpf;

internal static class ThemeExtensions
{
	internal static ColorPair ToPairedColor(this Hue hue)
	{
		return new ColorPair(hue.Color, hue.Foreground);
	}

	internal static void SetPalette(this Theme theme, Palette palette)
	{
		List<Hue> list = palette.PrimarySwatch.PrimaryHues.ToList();
		Hue hue = list[palette.PrimaryLightHueIndex];
		Hue hue2 = list[palette.PrimaryMidHueIndex];
		Hue hue3 = list[palette.PrimaryDarkHueIndex];
		theme.PrimaryLight = hue.ToPairedColor();
		theme.PrimaryMid = hue2.ToPairedColor();
		theme.PrimaryDark = hue3.ToPairedColor();
	}

	public static BaseTheme GetBaseTheme(this Theme theme)
	{
		if (theme == null)
		{
			throw new ArgumentNullException("theme");
		}
		if (!(theme.Background.Color?.ContrastingForegroundColor() == Colors.White))
		{
			return BaseTheme.Light;
		}
		return BaseTheme.Dark;
	}

	public static void SetBaseTheme(this Theme theme, BaseTheme baseTheme)
	{
		switch (baseTheme)
		{
		case BaseTheme.Light:
			theme.SetLightTheme();
			return;
		case BaseTheme.Dark:
			theme.SetDarkTheme();
			return;
		}
		BaseTheme? systemTheme = Theme.GetSystemTheme();
		if (systemTheme.HasValue)
		{
			switch (systemTheme.GetValueOrDefault())
			{
			case BaseTheme.Light:
				theme.SetLightTheme();
				break;
			case BaseTheme.Dark:
				theme.SetDarkTheme();
				break;
			}
		}
	}

	public static void SetLightTheme(this Theme theme)
	{
		theme.Background = BaseThemeColors.Neutral900;
		theme.Foreground = BaseThemeColors.Black900;
		theme.ForegroundLight = BaseThemeColors.Black500;
		theme.ValidationError = Color.FromArgb(byte.MaxValue, 176, 0, 32);
		theme.Badgeds.DarkBackground = BaseThemeColors.Neutral100;
		theme.Badgeds.DarkForeground = BaseThemeColors.Neutral900;
		theme.Badgeds.LightBackground = BaseThemeColors.Neutral900;
		theme.Badgeds.LightForeground = BaseThemeColors.Black900;
		theme.Buttons.FlatClick = BaseThemeColors.Neutral800;
		theme.Buttons.Ripple = BaseThemeColors.Neutral700;
		theme.Buttons.FlatRipple = BaseThemeColors.Neutral700;
		theme.SnackBars.Ripple = BaseThemeColors.Neutral700;
		theme.SnackBars.Background = BaseThemeColors.Neutral100;
		theme.SnackBars.MouseOver = BaseThemeColors.Neutral200;
		theme.Cards.Background = BaseThemeColors.White1000;
		theme.CheckBoxes.Disabled = BaseThemeColors.Neutral700;
		theme.CheckBoxes.UncheckedBorder = BaseThemeColors.Black100;
		theme.CheckBoxes.Off = BaseThemeColors.Black500;
		theme.Chips.Background = Color.FromArgb(18, 0, 0, 0);
		theme.Chips.OutlineBorder = BaseThemeColors.Black100;
		theme.ColorZones.DarkBackground = BaseThemeColors.Neutral100;
		theme.ColorZones.DarkForeground = BaseThemeColors.Neutral900;
		theme.ColorZones.LightBackground = BaseThemeColors.Neutral900;
		theme.ColorZones.LightForeground = BaseThemeColors.Black900;
		theme.ComboBoxes.Disabled = BaseThemeColors.Neutral700;
		theme.ComboBoxes.FilledBackground = BaseThemeColors.Black50;
		theme.ComboBoxes.HoverBackground = BaseThemeColors.Black100;
		theme.ComboBoxes.OutlineInactiveBorder = BaseThemeColors.Black200;
		theme.ComboBoxes.Popups.DarkBackground = BaseThemeColors.Neutral100;
		theme.ComboBoxes.Popups.DarkForeground = BaseThemeColors.Neutral900;
		theme.ComboBoxes.Popups.LightBackground = BaseThemeColors.Neutral900;
		theme.ComboBoxes.Popups.LightForeground = BaseThemeColors.Black900;
		theme.DataGrids.Border = BaseThemeColors.Black100;
		theme.DataGrids.ButtonPressed = BaseThemeColors.Neutral800;
		theme.DataGrids.ComboBoxHover = BaseThemeColors.Black100;
		theme.DataGrids.ComboBoxSelected = BaseThemeColors.Neutral800;
		theme.DataGrids.PopupBorder = BaseThemeColors.Black100;
		theme.DataGrids.RowHoverBackground = BaseThemeColors.Black50;
		theme.DataGrids.Selected = BaseThemeColors.Neutral800;
		theme.DataGrids.ColumnHeaderForeground = BaseThemeColors.Black700;
		theme.TextBoxes.Border = BaseThemeColors.Black500;
		theme.TextBoxes.OutlineBorder = BaseThemeColors.Black700;
		theme.TextBoxes.DisabledBackground = BaseThemeColors.Black50;
		theme.TextBoxes.FilledBackground = BaseThemeColors.Black50;
		theme.TextBoxes.HoverBackground = BaseThemeColors.Black100;
		theme.TextBoxes.OutlineInactiveBorder = BaseThemeColors.Black200;
		theme.GridSplitters.Background = BaseThemeColors.Black100;
		theme.GridSplitters.PreviewBackground = BaseThemeColors.Neutral800;
		theme.Headers.Foreground = BaseThemeColors.Black700;
		theme.ListBoxItems.Border = BaseThemeColors.Black100;
		theme.ListBoxItems.Selected = BaseThemeColors.Black100;
		theme.ListViews.Hover = BaseThemeColors.Black100;
		theme.ListViews.Selected = BaseThemeColors.Neutral800;
		theme.ListViews.Separator = BaseThemeColors.Black100;
		theme.RadioButtons.Border = BaseThemeColors.Black100;
		theme.RadioButtons.Checked = BaseThemeColors.Black100;
		theme.RadioButtons.Disabled = BaseThemeColors.Neutral700;
		theme.RadioButtons.Outline = BaseThemeColors.Black500;
		theme.RadioButtons.Chips.CheckedBackground = BaseThemeColors.Black100;
		theme.ScrollBars.ActiveBackground = BaseThemeColors.Black100;
		theme.ScrollBars.Foreground = BaseThemeColors.Neutral800;
		theme.ScrollBars.RepeatButtonBackground = BaseThemeColors.Neutral800;
		theme.Separators.Background = BaseThemeColors.Neutral800;
		theme.TabControls.Divider = BaseThemeColors.Black100;
		theme.ToolBars.Background = BaseThemeColors.Neutral900;
		theme.ToolBars.Separator = BaseThemeColors.Black100;
		theme.ToolBars.Thumbs.Foreground = BaseThemeColors.Black100;
		theme.ToolBars.Items.Background = BaseThemeColors.Neutral800;
		theme.ToolBars.Items.Foreground = BaseThemeColors.Neutral300;
		theme.ToolBars.Overflows.Border = BaseThemeColors.Black100;
		theme.ToggleButtons.Background = BaseThemeColors.Neutral800;
		theme.ToggleButtons.Foreground = BaseThemeColors.Neutral300;
		theme.ToggleButtons.Switches.TrackOffBackground = BaseThemeColors.White1000;
		theme.ToolTips.Background = BaseThemeColors.Neutral400;
	}

	public static void SetDarkTheme(this Theme theme)
	{
		theme.Background = BaseThemeColors.Neutral100;
		theme.Foreground = BaseThemeColors.White900;
		theme.ForegroundLight = BaseThemeColors.White500;
		theme.ValidationError = Color.FromArgb(byte.MaxValue, 207, 102, 121);
		theme.Badgeds.DarkBackground = BaseThemeColors.Neutral100;
		theme.Badgeds.DarkForeground = BaseThemeColors.Neutral900;
		theme.Badgeds.LightBackground = BaseThemeColors.Neutral900;
		theme.Badgeds.LightForeground = BaseThemeColors.Black900;
		theme.Buttons.FlatClick = Color.FromArgb(25, 117, 117, 117);
		theme.Buttons.Ripple = BaseThemeColors.Neutral700;
		theme.Buttons.FlatRipple = BaseThemeColors.Neutral700;
		theme.SnackBars.Ripple = BaseThemeColors.Neutral700;
		theme.SnackBars.Background = BaseThemeColors.Neutral800;
		theme.SnackBars.MouseOver = BaseThemeColors.Neutral700;
		theme.Cards.Background = BaseThemeColors.Neutral200;
		theme.CheckBoxes.Disabled = BaseThemeColors.Neutral300;
		theme.CheckBoxes.UncheckedBorder = BaseThemeColors.White100;
		theme.CheckBoxes.Off = BaseThemeColors.White500;
		theme.Chips.Background = Color.FromArgb(byte.MaxValue, 46, 60, 67);
		theme.Chips.OutlineBorder = BaseThemeColors.White100;
		theme.ColorZones.DarkBackground = BaseThemeColors.Neutral100;
		theme.ColorZones.DarkForeground = BaseThemeColors.Neutral900;
		theme.ColorZones.LightBackground = BaseThemeColors.Neutral900;
		theme.ColorZones.LightForeground = BaseThemeColors.Black900;
		theme.ComboBoxes.Disabled = BaseThemeColors.Neutral300;
		theme.ComboBoxes.FilledBackground = BaseThemeColors.White100;
		theme.ComboBoxes.HoverBackground = BaseThemeColors.White100;
		theme.ComboBoxes.OutlineInactiveBorder = BaseThemeColors.White200;
		theme.ComboBoxes.Popups.DarkBackground = BaseThemeColors.Neutral100;
		theme.ComboBoxes.Popups.DarkForeground = BaseThemeColors.Neutral900;
		theme.ComboBoxes.Popups.LightBackground = BaseThemeColors.Neutral900;
		theme.ComboBoxes.Popups.LightForeground = BaseThemeColors.Black900;
		theme.DataGrids.Border = BaseThemeColors.White100;
		theme.DataGrids.ButtonPressed = BaseThemeColors.Neutral400;
		theme.DataGrids.ComboBoxHover = BaseThemeColors.White100;
		theme.DataGrids.ComboBoxSelected = BaseThemeColors.Neutral400;
		theme.DataGrids.PopupBorder = BaseThemeColors.White100;
		theme.DataGrids.RowHoverBackground = BaseThemeColors.White100;
		theme.DataGrids.Selected = BaseThemeColors.Neutral400;
		theme.DataGrids.ColumnHeaderForeground = BaseThemeColors.White700;
		theme.TextBoxes.Border = BaseThemeColors.White500;
		theme.TextBoxes.OutlineBorder = BaseThemeColors.White700;
		theme.TextBoxes.DisabledBackground = BaseThemeColors.White50;
		theme.TextBoxes.FilledBackground = BaseThemeColors.White100;
		theme.TextBoxes.HoverBackground = BaseThemeColors.White100;
		theme.TextBoxes.OutlineInactiveBorder = BaseThemeColors.White200;
		theme.GridSplitters.Background = BaseThemeColors.White100;
		theme.GridSplitters.PreviewBackground = BaseThemeColors.Neutral400;
		theme.Headers.Foreground = BaseThemeColors.White700;
		theme.ListBoxItems.Border = BaseThemeColors.White100;
		theme.ListBoxItems.Selected = BaseThemeColors.White100;
		theme.ListViews.Hover = BaseThemeColors.White100;
		theme.ListViews.Selected = BaseThemeColors.Neutral400;
		theme.ListViews.Separator = BaseThemeColors.White100;
		theme.RadioButtons.Border = BaseThemeColors.White100;
		theme.RadioButtons.Checked = BaseThemeColors.White100;
		theme.RadioButtons.Disabled = BaseThemeColors.Neutral300;
		theme.RadioButtons.Outline = BaseThemeColors.White500;
		theme.RadioButtons.Chips.CheckedBackground = BaseThemeColors.White100;
		theme.ScrollBars.ActiveBackground = BaseThemeColors.White100;
		theme.ScrollBars.Foreground = BaseThemeColors.Neutral400;
		theme.ScrollBars.RepeatButtonBackground = BaseThemeColors.Neutral400;
		theme.Separators.Background = BaseThemeColors.Neutral400;
		theme.TabControls.Divider = BaseThemeColors.White100;
		theme.ToolBars.Background = BaseThemeColors.Neutral50;
		theme.ToolBars.Separator = BaseThemeColors.White100;
		theme.ToolBars.Thumbs.Foreground = BaseThemeColors.White100;
		theme.ToolBars.Items.Background = BaseThemeColors.Neutral800;
		theme.ToolBars.Items.Foreground = BaseThemeColors.Neutral300;
		theme.ToolBars.Overflows.Border = BaseThemeColors.White100;
		theme.ToggleButtons.Background = BaseThemeColors.Neutral800;
		theme.ToggleButtons.Foreground = BaseThemeColors.Neutral300;
		theme.ToggleButtons.Switches.TrackOffBackground = BaseThemeColors.Neutral200;
		theme.ToolTips.Background = BaseThemeColors.Neutral900;
	}

	public static void SetPrimaryColor(this Theme theme, Color primaryColor)
	{
		if (theme == null)
		{
			throw new ArgumentNullException("theme");
		}
		theme.PrimaryLight = primaryColor.Lighten();
		theme.PrimaryMid = primaryColor;
		theme.PrimaryDark = primaryColor.Darken();
	}

	public static void SetSecondaryColor(this Theme theme, Color secondaryColor)
	{
		if (theme == null)
		{
			throw new ArgumentNullException("theme");
		}
		theme.SecondaryLight = secondaryColor.Lighten();
		theme.SecondaryMid = secondaryColor;
		theme.SecondaryDark = secondaryColor.Darken();
	}
}
