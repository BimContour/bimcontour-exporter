using System.Collections;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Media;

namespace MahApps.Metro.Controls;

internal static class BuildInColorPalettes
{
	public static readonly DependencyProperty MaximumRecentColorsCountProperty = DependencyProperty.RegisterAttached("MaximumRecentColorsCount", typeof(int), typeof(BuildInColorPalettes), new PropertyMetadata(10));

	public static Color[] StandardColorsPalette { get; } = new Color[19]
	{
		Colors.Transparent,
		Colors.White,
		Colors.LightGray,
		Colors.Gray,
		Colors.Black,
		Colors.DarkRed,
		Colors.Red,
		Colors.Orange,
		Colors.Brown,
		Colors.Yellow,
		Colors.LimeGreen,
		Colors.Green,
		Colors.DarkTurquoise,
		Colors.Aqua,
		Colors.Navy,
		Colors.Blue,
		Colors.Indigo,
		Colors.Purple,
		Colors.Fuchsia
	};

	public static ObservableCollection<Color> WpfColorsPalette { get; } = new ObservableCollection<Color>(from x in typeof(Colors).GetProperties()
		where x.PropertyType == typeof(Color)
		select (Color)x.GetValue(null) into c
		orderby new HSVColor(c).Hue, new HSVColor(c).Saturation, new HSVColor(c).Value descending
		select c);

	public static ObservableCollection<Color?> RecentColors { get; } = new ObservableCollection<Color?>();

	public static void AddColorToRecentColors(Color? color, IEnumerable recentColors, int maxCount)
	{
		if (!(recentColors is ObservableCollection<Color?> observableCollection))
		{
			return;
		}
		int num = observableCollection.IndexOf(color);
		if (num > 0)
		{
			observableCollection.Move(num, 0);
		}
		else if (num < 0)
		{
			if (observableCollection.Count >= maxCount)
			{
				observableCollection.RemoveAt(maxCount - 1);
			}
			observableCollection.Insert(0, color);
		}
	}

	[AttachedPropertyBrowsableForType(typeof(ColorPickerBase))]
	public static int GetMaximumRecentColorsCount(DependencyObject obj)
	{
		return (int)obj.GetValue(MaximumRecentColorsCountProperty);
	}

	[AttachedPropertyBrowsableForType(typeof(ColorPickerBase))]
	public static void SetMaximumRecentColorsCount(DependencyObject obj, int value)
	{
		obj.SetValue(MaximumRecentColorsCountProperty, value);
	}
}
