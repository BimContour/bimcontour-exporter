using System;
using System.Windows.Media;
using MaterialDesignColors;
using Microsoft.Win32;

namespace MaterialDesignThemes.Wpf;

internal class Theme
{
	public class Badged
	{
		private readonly Theme _theme;

		private ColorReference _darkBackground;

		private ColorReference _darkForeground;

		private ColorReference _lightBackground;

		private ColorReference _lightForeground;

		public ColorReference DarkBackground
		{
			get
			{
				return _theme.Resolve(_darkBackground);
			}
			set
			{
				_darkBackground = value;
			}
		}

		public ColorReference DarkForeground
		{
			get
			{
				return _theme.Resolve(_darkForeground);
			}
			set
			{
				_darkForeground = value;
			}
		}

		public ColorReference LightBackground
		{
			get
			{
				return _theme.Resolve(_lightBackground);
			}
			set
			{
				_lightBackground = value;
			}
		}

		public ColorReference LightForeground
		{
			get
			{
				return _theme.Resolve(_lightForeground);
			}
			set
			{
				_lightForeground = value;
			}
		}

		public Badged(Theme theme)
		{
			_theme = theme ?? throw new ArgumentNullException("theme");
		}
	}

	public class Button
	{
		private readonly Theme _theme;

		private ColorReference _flatClick;

		private ColorReference _ripple;

		private ColorReference _flatRipple;

		public ColorReference FlatClick
		{
			get
			{
				return _theme.Resolve(_flatClick);
			}
			set
			{
				_flatClick = value;
			}
		}

		public ColorReference Ripple
		{
			get
			{
				return _theme.Resolve(_ripple);
			}
			set
			{
				_ripple = value;
			}
		}

		public ColorReference FlatRipple
		{
			get
			{
				return _theme.Resolve(_flatRipple);
			}
			set
			{
				_flatRipple = value;
			}
		}

		public Button(Theme theme)
		{
			_theme = theme ?? throw new ArgumentNullException("theme");
		}
	}

	public class SnackBar
	{
		private readonly Theme _theme;

		private ColorReference _ripple;

		private ColorReference _background;

		private ColorReference _mouseOver;

		public ColorReference Ripple
		{
			get
			{
				return _theme.Resolve(_ripple);
			}
			set
			{
				_ripple = value;
			}
		}

		public ColorReference Background
		{
			get
			{
				return _theme.Resolve(_background);
			}
			set
			{
				_background = value;
			}
		}

		public ColorReference MouseOver
		{
			get
			{
				return _theme.Resolve(_mouseOver);
			}
			set
			{
				_mouseOver = value;
			}
		}

		public SnackBar(Theme theme)
		{
			_theme = theme ?? throw new ArgumentNullException("theme");
		}
	}

	public class Card
	{
		private readonly Theme _theme;

		private ColorReference _background;

		public ColorReference Background
		{
			get
			{
				return _theme.Resolve(_background);
			}
			set
			{
				_background = value;
			}
		}

		public Card(Theme theme)
		{
			_theme = theme ?? throw new ArgumentNullException("theme");
		}
	}

	public class CheckBox
	{
		private readonly Theme _theme;

		private ColorReference _disabled;

		private ColorReference _uncheckedBorder;

		private ColorReference _off;

		public ColorReference Disabled
		{
			get
			{
				return _theme.Resolve(_disabled);
			}
			set
			{
				_disabled = value;
			}
		}

		public ColorReference UncheckedBorder
		{
			get
			{
				return _theme.Resolve(_uncheckedBorder);
			}
			set
			{
				_uncheckedBorder = value;
			}
		}

		public ColorReference Off
		{
			get
			{
				return _theme.Resolve(_off);
			}
			set
			{
				_off = value;
			}
		}

		public CheckBox(Theme theme)
		{
			_theme = theme ?? throw new ArgumentNullException("theme");
		}
	}

	public class Chip
	{
		private readonly Theme _theme;

		private ColorReference _background;

		private ColorReference _outlineBorder;

		public ColorReference Background
		{
			get
			{
				return _theme.Resolve(_background);
			}
			set
			{
				_background = value;
			}
		}

		public ColorReference OutlineBorder
		{
			get
			{
				return _theme.Resolve(_outlineBorder);
			}
			set
			{
				_outlineBorder = value;
			}
		}

		public Chip(Theme theme)
		{
			_theme = theme ?? throw new ArgumentNullException("theme");
		}
	}

	public class ColorZone
	{
		private readonly Theme _theme;

		private ColorReference _darkBackground;

		private ColorReference _darkForeground;

		private ColorReference _lightBackground;

		private ColorReference _lightForeground;

		public ColorReference DarkBackground
		{
			get
			{
				return _theme.Resolve(_darkBackground);
			}
			set
			{
				_darkBackground = value;
			}
		}

		public ColorReference DarkForeground
		{
			get
			{
				return _theme.Resolve(_darkForeground);
			}
			set
			{
				_darkForeground = value;
			}
		}

		public ColorReference LightBackground
		{
			get
			{
				return _theme.Resolve(_lightBackground);
			}
			set
			{
				_lightBackground = value;
			}
		}

		public ColorReference LightForeground
		{
			get
			{
				return _theme.Resolve(_lightForeground);
			}
			set
			{
				_lightForeground = value;
			}
		}

		public ColorZone(Theme theme)
		{
			_theme = theme ?? throw new ArgumentNullException("theme");
		}
	}

	public class ComboBox
	{
		public class Popup
		{
			private readonly Theme _theme;

			private ColorReference _darkBackground;

			private ColorReference _darkForeground;

			private ColorReference _lightBackground;

			private ColorReference _lightForeground;

			public ColorReference DarkBackground
			{
				get
				{
					return _theme.Resolve(_darkBackground);
				}
				set
				{
					_darkBackground = value;
				}
			}

			public ColorReference DarkForeground
			{
				get
				{
					return _theme.Resolve(_darkForeground);
				}
				set
				{
					_darkForeground = value;
				}
			}

			public ColorReference LightBackground
			{
				get
				{
					return _theme.Resolve(_lightBackground);
				}
				set
				{
					_lightBackground = value;
				}
			}

			public ColorReference LightForeground
			{
				get
				{
					return _theme.Resolve(_lightForeground);
				}
				set
				{
					_lightForeground = value;
				}
			}

			public Popup(Theme theme)
			{
				_theme = theme ?? throw new ArgumentNullException("theme");
			}
		}

		private readonly Theme _theme;

		private ColorReference _disabled;

		private ColorReference _filledBackground;

		private ColorReference _hoverBackground;

		private ColorReference _outlineInactiveBorder;

		public ColorReference Disabled
		{
			get
			{
				return _theme.Resolve(_disabled);
			}
			set
			{
				_disabled = value;
			}
		}

		public ColorReference FilledBackground
		{
			get
			{
				return _theme.Resolve(_filledBackground);
			}
			set
			{
				_filledBackground = value;
			}
		}

		public ColorReference HoverBackground
		{
			get
			{
				return _theme.Resolve(_hoverBackground);
			}
			set
			{
				_hoverBackground = value;
			}
		}

		public ColorReference OutlineInactiveBorder
		{
			get
			{
				return _theme.Resolve(_outlineInactiveBorder);
			}
			set
			{
				_outlineInactiveBorder = value;
			}
		}

		public Popup Popups { get; set; }

		public ComboBox(Theme theme)
		{
			_theme = theme ?? throw new ArgumentNullException("theme");
			Popups = new Popup(theme);
		}
	}

	public class DataGrid
	{
		private readonly Theme _theme;

		private ColorReference _border;

		private ColorReference _buttonPressed;

		private ColorReference _comboBoxHover;

		private ColorReference _comboBoxSelected;

		private ColorReference _popupBorder;

		private ColorReference _rowHoverBackground;

		private ColorReference _selected;

		private ColorReference _columnHeaderForeground;

		public ColorReference Border
		{
			get
			{
				return _theme.Resolve(_border);
			}
			set
			{
				_border = value;
			}
		}

		public ColorReference ButtonPressed
		{
			get
			{
				return _theme.Resolve(_buttonPressed);
			}
			set
			{
				_buttonPressed = value;
			}
		}

		public ColorReference ComboBoxHover
		{
			get
			{
				return _theme.Resolve(_comboBoxHover);
			}
			set
			{
				_comboBoxHover = value;
			}
		}

		public ColorReference ComboBoxSelected
		{
			get
			{
				return _theme.Resolve(_comboBoxSelected);
			}
			set
			{
				_comboBoxSelected = value;
			}
		}

		public ColorReference PopupBorder
		{
			get
			{
				return _theme.Resolve(_popupBorder);
			}
			set
			{
				_popupBorder = value;
			}
		}

		public ColorReference RowHoverBackground
		{
			get
			{
				return _theme.Resolve(_rowHoverBackground);
			}
			set
			{
				_rowHoverBackground = value;
			}
		}

		public ColorReference Selected
		{
			get
			{
				return _theme.Resolve(_selected);
			}
			set
			{
				_selected = value;
			}
		}

		public ColorReference ColumnHeaderForeground
		{
			get
			{
				return _theme.Resolve(_columnHeaderForeground);
			}
			set
			{
				_columnHeaderForeground = value;
			}
		}

		public DataGrid(Theme theme)
		{
			_theme = theme ?? throw new ArgumentNullException("theme");
		}
	}

	public class TextBox
	{
		private readonly Theme _theme;

		private ColorReference _border;

		private ColorReference _outlineBorder;

		private ColorReference _disabledBackground;

		private ColorReference _filledBackground;

		private ColorReference _hoverBackground;

		private ColorReference _outlineInactiveBorder;

		public ColorReference Border
		{
			get
			{
				return _theme.Resolve(_border);
			}
			set
			{
				_border = value;
			}
		}

		public ColorReference OutlineBorder
		{
			get
			{
				return _theme.Resolve(_outlineBorder);
			}
			set
			{
				_outlineBorder = value;
			}
		}

		public ColorReference DisabledBackground
		{
			get
			{
				return _theme.Resolve(_disabledBackground);
			}
			set
			{
				_disabledBackground = value;
			}
		}

		public ColorReference FilledBackground
		{
			get
			{
				return _theme.Resolve(_filledBackground);
			}
			set
			{
				_filledBackground = value;
			}
		}

		public ColorReference HoverBackground
		{
			get
			{
				return _theme.Resolve(_hoverBackground);
			}
			set
			{
				_hoverBackground = value;
			}
		}

		public ColorReference OutlineInactiveBorder
		{
			get
			{
				return _theme.Resolve(_outlineInactiveBorder);
			}
			set
			{
				_outlineInactiveBorder = value;
			}
		}

		public TextBox(Theme theme)
		{
			_theme = theme ?? throw new ArgumentNullException("theme");
		}
	}

	public class GridSplitter
	{
		private readonly Theme _theme;

		private ColorReference _background;

		private ColorReference _previewBackground;

		public ColorReference Background
		{
			get
			{
				return _theme.Resolve(_background);
			}
			set
			{
				_background = value;
			}
		}

		public ColorReference PreviewBackground
		{
			get
			{
				return _theme.Resolve(_previewBackground);
			}
			set
			{
				_previewBackground = value;
			}
		}

		public GridSplitter(Theme theme)
		{
			_theme = theme ?? throw new ArgumentNullException("theme");
		}
	}

	public class Header
	{
		private readonly Theme _theme;

		private ColorReference _foreground;

		public ColorReference Foreground
		{
			get
			{
				return _theme.Resolve(_foreground);
			}
			set
			{
				_foreground = value;
			}
		}

		public Header(Theme theme)
		{
			_theme = theme ?? throw new ArgumentNullException("theme");
		}
	}

	public class ListBoxItem
	{
		private readonly Theme _theme;

		private ColorReference _border;

		private ColorReference _selected;

		public ColorReference Border
		{
			get
			{
				return _theme.Resolve(_border);
			}
			set
			{
				_border = value;
			}
		}

		public ColorReference Selected
		{
			get
			{
				return _theme.Resolve(_selected);
			}
			set
			{
				_selected = value;
			}
		}

		public ListBoxItem(Theme theme)
		{
			_theme = theme ?? throw new ArgumentNullException("theme");
		}
	}

	public class ListView
	{
		private readonly Theme _theme;

		private ColorReference _hover;

		private ColorReference _selected;

		private ColorReference _separator;

		public ColorReference Hover
		{
			get
			{
				return _theme.Resolve(_hover);
			}
			set
			{
				_hover = value;
			}
		}

		public ColorReference Selected
		{
			get
			{
				return _theme.Resolve(_selected);
			}
			set
			{
				_selected = value;
			}
		}

		public ColorReference Separator
		{
			get
			{
				return _theme.Resolve(_separator);
			}
			set
			{
				_separator = value;
			}
		}

		public ListView(Theme theme)
		{
			_theme = theme ?? throw new ArgumentNullException("theme");
		}
	}

	public class RadioButton
	{
		public class Chip
		{
			private readonly Theme _theme;

			private ColorReference _checkedBackground;

			public ColorReference CheckedBackground
			{
				get
				{
					return _theme.Resolve(_checkedBackground);
				}
				set
				{
					_checkedBackground = value;
				}
			}

			public Chip(Theme theme)
			{
				_theme = theme ?? throw new ArgumentNullException("theme");
			}
		}

		private readonly Theme _theme;

		private ColorReference _border;

		private ColorReference _checked;

		private ColorReference _disabled;

		private ColorReference _outline;

		public ColorReference Border
		{
			get
			{
				return _theme.Resolve(_border);
			}
			set
			{
				_border = value;
			}
		}

		public ColorReference Checked
		{
			get
			{
				return _theme.Resolve(_checked);
			}
			set
			{
				_checked = value;
			}
		}

		public ColorReference Disabled
		{
			get
			{
				return _theme.Resolve(_disabled);
			}
			set
			{
				_disabled = value;
			}
		}

		public ColorReference Outline
		{
			get
			{
				return _theme.Resolve(_outline);
			}
			set
			{
				_outline = value;
			}
		}

		public Chip Chips { get; set; }

		public RadioButton(Theme theme)
		{
			_theme = theme ?? throw new ArgumentNullException("theme");
			Chips = new Chip(theme);
		}
	}

	public class ScrollBar
	{
		private readonly Theme _theme;

		private ColorReference _activeBackground;

		private ColorReference _foreground;

		private ColorReference _repeatButtonBackground;

		public ColorReference ActiveBackground
		{
			get
			{
				return _theme.Resolve(_activeBackground);
			}
			set
			{
				_activeBackground = value;
			}
		}

		public ColorReference Foreground
		{
			get
			{
				return _theme.Resolve(_foreground);
			}
			set
			{
				_foreground = value;
			}
		}

		public ColorReference RepeatButtonBackground
		{
			get
			{
				return _theme.Resolve(_repeatButtonBackground);
			}
			set
			{
				_repeatButtonBackground = value;
			}
		}

		public ScrollBar(Theme theme)
		{
			_theme = theme ?? throw new ArgumentNullException("theme");
		}
	}

	public class Separator
	{
		private readonly Theme _theme;

		private ColorReference _background;

		public ColorReference Background
		{
			get
			{
				return _theme.Resolve(_background);
			}
			set
			{
				_background = value;
			}
		}

		public Separator(Theme theme)
		{
			_theme = theme ?? throw new ArgumentNullException("theme");
		}
	}

	public class TabControl
	{
		private readonly Theme _theme;

		private ColorReference _divider;

		public ColorReference Divider
		{
			get
			{
				return _theme.Resolve(_divider);
			}
			set
			{
				_divider = value;
			}
		}

		public TabControl(Theme theme)
		{
			_theme = theme ?? throw new ArgumentNullException("theme");
		}
	}

	public class ToolBar
	{
		public class Thumb
		{
			private readonly Theme _theme;

			private ColorReference _foreground;

			public ColorReference Foreground
			{
				get
				{
					return _theme.Resolve(_foreground);
				}
				set
				{
					_foreground = value;
				}
			}

			public Thumb(Theme theme)
			{
				_theme = theme ?? throw new ArgumentNullException("theme");
			}
		}

		public class Item
		{
			private readonly Theme _theme;

			private ColorReference _background;

			private ColorReference _foreground;

			public ColorReference Background
			{
				get
				{
					return _theme.Resolve(_background);
				}
				set
				{
					_background = value;
				}
			}

			public ColorReference Foreground
			{
				get
				{
					return _theme.Resolve(_foreground);
				}
				set
				{
					_foreground = value;
				}
			}

			public Item(Theme theme)
			{
				_theme = theme ?? throw new ArgumentNullException("theme");
			}
		}

		public class Overflow
		{
			private readonly Theme _theme;

			private ColorReference _border;

			public ColorReference Border
			{
				get
				{
					return _theme.Resolve(_border);
				}
				set
				{
					_border = value;
				}
			}

			public Overflow(Theme theme)
			{
				_theme = theme ?? throw new ArgumentNullException("theme");
			}
		}

		private readonly Theme _theme;

		private ColorReference _background;

		private ColorReference _separator;

		public ColorReference Background
		{
			get
			{
				return _theme.Resolve(_background);
			}
			set
			{
				_background = value;
			}
		}

		public ColorReference Separator
		{
			get
			{
				return _theme.Resolve(_separator);
			}
			set
			{
				_separator = value;
			}
		}

		public Thumb Thumbs { get; set; }

		public Item Items { get; set; }

		public Overflow Overflows { get; set; }

		public ToolBar(Theme theme)
		{
			_theme = theme ?? throw new ArgumentNullException("theme");
			Thumbs = new Thumb(theme);
			Items = new Item(theme);
			Overflows = new Overflow(theme);
		}
	}

	public class ToggleButton
	{
		public class Switch
		{
			private readonly Theme _theme;

			private ColorReference _trackOffBackground;

			public ColorReference TrackOffBackground
			{
				get
				{
					return _theme.Resolve(_trackOffBackground);
				}
				set
				{
					_trackOffBackground = value;
				}
			}

			public Switch(Theme theme)
			{
				_theme = theme ?? throw new ArgumentNullException("theme");
			}
		}

		private readonly Theme _theme;

		private ColorReference _background;

		private ColorReference _foreground;

		public ColorReference Background
		{
			get
			{
				return _theme.Resolve(_background);
			}
			set
			{
				_background = value;
			}
		}

		public ColorReference Foreground
		{
			get
			{
				return _theme.Resolve(_foreground);
			}
			set
			{
				_foreground = value;
			}
		}

		public Switch Switches { get; set; }

		public ToggleButton(Theme theme)
		{
			_theme = theme ?? throw new ArgumentNullException("theme");
			Switches = new Switch(theme);
		}
	}

	public class ToolTip
	{
		private readonly Theme _theme;

		private ColorReference _background;

		public ColorReference Background
		{
			get
			{
				return _theme.Resolve(_background);
			}
			set
			{
				_background = value;
			}
		}

		public ToolTip(Theme theme)
		{
			_theme = theme ?? throw new ArgumentNullException("theme");
		}
	}

	private ColorReference _background;

	private ColorReference _foreground;

	private ColorReference _foregroundLight;

	private ColorReference _validationError;

	public ColorAdjustment? ColorAdjustment { get; set; }

	public ColorPair SecondaryLight { get; set; }

	public ColorPair SecondaryMid { get; set; }

	public ColorPair SecondaryDark { get; set; }

	public ColorPair PrimaryLight { get; set; }

	public ColorPair PrimaryMid { get; set; }

	public ColorPair PrimaryDark { get; set; }

	public ColorReference Background
	{
		get
		{
			return Resolve(_background);
		}
		set
		{
			_background = value;
		}
	}

	public ColorReference Foreground
	{
		get
		{
			return Resolve(_foreground);
		}
		set
		{
			_foreground = value;
		}
	}

	public ColorReference ForegroundLight
	{
		get
		{
			return Resolve(_foregroundLight);
		}
		set
		{
			_foregroundLight = value;
		}
	}

	public ColorReference ValidationError
	{
		get
		{
			return Resolve(_validationError);
		}
		set
		{
			_validationError = value;
		}
	}

	public Badged Badgeds { get; set; }

	public Button Buttons { get; set; }

	public SnackBar SnackBars { get; set; }

	public Card Cards { get; set; }

	public CheckBox CheckBoxes { get; set; }

	public Chip Chips { get; set; }

	public ColorZone ColorZones { get; set; }

	public ComboBox ComboBoxes { get; set; }

	public DataGrid DataGrids { get; set; }

	public TextBox TextBoxes { get; set; }

	public GridSplitter GridSplitters { get; set; }

	public Header Headers { get; set; }

	public ListBoxItem ListBoxItems { get; set; }

	public ListView ListViews { get; set; }

	public RadioButton RadioButtons { get; set; }

	public ScrollBar ScrollBars { get; set; }

	public Separator Separators { get; set; }

	public TabControl TabControls { get; set; }

	public ToolBar ToolBars { get; set; }

	public ToggleButton ToggleButtons { get; set; }

	public ToolTip ToolTips { get; set; }

	public static BaseTheme? GetSystemTheme()
	{
		try
		{
			object value = Registry.GetValue("HKEY_CURRENT_USER\\Software\\Microsoft\\Windows\\CurrentVersion\\Themes\\Personalize", "AppsUseLightTheme", null);
			if (value == null)
			{
				return null;
			}
			return Convert.ToBoolean(value) ? BaseTheme.Light : BaseTheme.Dark;
		}
		catch (Exception)
		{
			return null;
		}
	}

	public static Theme Create(BaseTheme baseTheme, Color primary, Color secondary)
	{
		Theme theme = new Theme();
		theme.SetBaseTheme(baseTheme);
		theme.SetPrimaryColor(primary);
		theme.SetSecondaryColor(secondary);
		return theme;
	}

	internal ColorReference Resolve(ColorReference colorReference)
	{
		return colorReference.ThemeReference switch
		{
			ThemeColorReference.SecondaryLight => new ColorReference(colorReference.ThemeReference, SecondaryLight.Color), 
			ThemeColorReference.SecondaryMid => new ColorReference(colorReference.ThemeReference, SecondaryMid.Color), 
			ThemeColorReference.SecondaryDark => new ColorReference(colorReference.ThemeReference, SecondaryDark.Color), 
			ThemeColorReference.PrimaryLight => new ColorReference(colorReference.ThemeReference, PrimaryLight.Color), 
			ThemeColorReference.PrimaryMid => new ColorReference(colorReference.ThemeReference, PrimaryMid.Color), 
			ThemeColorReference.PrimaryDark => new ColorReference(colorReference.ThemeReference, PrimaryDark.Color), 
			_ => colorReference, 
		};
	}

	public Theme()
	{
		Badgeds = new Badged(this);
		Buttons = new Button(this);
		SnackBars = new SnackBar(this);
		Cards = new Card(this);
		CheckBoxes = new CheckBox(this);
		Chips = new Chip(this);
		ColorZones = new ColorZone(this);
		ComboBoxes = new ComboBox(this);
		DataGrids = new DataGrid(this);
		TextBoxes = new TextBox(this);
		GridSplitters = new GridSplitter(this);
		Headers = new Header(this);
		ListBoxItems = new ListBoxItem(this);
		ListViews = new ListView(this);
		RadioButtons = new RadioButton(this);
		ScrollBars = new ScrollBar(this);
		Separators = new Separator(this);
		TabControls = new TabControl(this);
		ToolBars = new ToolBar(this);
		ToggleButtons = new ToggleButton(this);
		ToolTips = new ToolTip(this);
	}
}
