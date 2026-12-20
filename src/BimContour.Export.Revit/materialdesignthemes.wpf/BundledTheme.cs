using System.Windows;
using MaterialDesignColors;

namespace MaterialDesignThemes.Wpf;

internal class BundledTheme : ResourceDictionary, IMaterialDesignThemeDictionary
{
	private BaseTheme? _baseTheme;

	private PrimaryColor? _primaryColor;

	private SecondaryColor? _secondaryColor;

	private ColorAdjustment? _colorAdjustment;

	public BaseTheme? BaseTheme
	{
		get
		{
			return _baseTheme;
		}
		set
		{
			if (_baseTheme != value)
			{
				_baseTheme = value;
				SetTheme();
			}
		}
	}

	public PrimaryColor? PrimaryColor
	{
		get
		{
			return _primaryColor;
		}
		set
		{
			if (_primaryColor != value)
			{
				_primaryColor = value;
				SetTheme();
			}
		}
	}

	public SecondaryColor? SecondaryColor
	{
		get
		{
			return _secondaryColor;
		}
		set
		{
			if (_secondaryColor != value)
			{
				_secondaryColor = value;
				SetTheme();
			}
		}
	}

	public ColorAdjustment? ColorAdjustment
	{
		get
		{
			return _colorAdjustment;
		}
		set
		{
			if (_colorAdjustment != value)
			{
				_colorAdjustment = value;
				SetTheme();
			}
		}
	}

	private void SetTheme()
	{
		BaseTheme? baseTheme = BaseTheme;
		if (!baseTheme.HasValue)
		{
			return;
		}
		BaseTheme valueOrDefault = baseTheme.GetValueOrDefault();
		PrimaryColor? primaryColor = PrimaryColor;
		if (primaryColor.HasValue)
		{
			PrimaryColor valueOrDefault2 = primaryColor.GetValueOrDefault();
			SecondaryColor? secondaryColor = SecondaryColor;
			if (secondaryColor.HasValue)
			{
				SecondaryColor valueOrDefault3 = secondaryColor.GetValueOrDefault();
				Theme theme = Theme.Create(valueOrDefault, SwatchHelper.Lookup[(MaterialDesignColor)valueOrDefault2], SwatchHelper.Lookup[(MaterialDesignColor)valueOrDefault3]);
				theme.ColorAdjustment = ColorAdjustment;
				ApplyTheme(theme);
			}
		}
	}

	protected virtual void ApplyTheme(Theme theme)
	{
		this.SetTheme(theme);
	}
}
