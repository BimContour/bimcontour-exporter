using System.Windows;
using MahApps.Metro.ValueBoxes;

namespace MahApps.Metro.Controls;

internal class HamburgerMenuItemBase : Freezable, IHamburgerMenuItemBase
{
	public static readonly DependencyProperty TagProperty = DependencyProperty.Register("Tag", typeof(object), typeof(HamburgerMenuItemBase), new PropertyMetadata(null));

	public static readonly DependencyProperty IsVisibleProperty = DependencyProperty.Register("IsVisible", typeof(bool), typeof(HamburgerMenuItemBase), new PropertyMetadata(BooleanBoxes.TrueBox));

	public object Tag
	{
		get
		{
			return GetValue(TagProperty);
		}
		set
		{
			SetValue(TagProperty, value);
		}
	}

	public bool IsVisible
	{
		get
		{
			return (bool)GetValue(IsVisibleProperty);
		}
		set
		{
			SetValue(IsVisibleProperty, BooleanBoxes.Box(value));
		}
	}

	protected override Freezable CreateInstanceCore()
	{
		return new HamburgerMenuItemBase();
	}
}
