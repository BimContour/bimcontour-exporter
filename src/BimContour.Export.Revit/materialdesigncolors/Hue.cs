using System;
using System.Windows.Media;

namespace MaterialDesignColors;

internal class Hue
{
	public string Name { get; }

	public Color Color { get; }

	public Color Foreground { get; }

	public Hue(string name, Color color, Color foreground)
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		Name = name;
		Color = color;
		Foreground = foreground;
	}

	public override string ToString()
	{
		return Name;
	}
}
