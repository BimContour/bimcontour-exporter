using System;
using System.Collections.Generic;
using System.Linq;

namespace MaterialDesignColors;

internal class Swatch
{
	public string Name { get; }

	public Hue ExemplarHue { get; }

	public Hue? SecondaryExemplarHue { get; }

	public IList<Hue> PrimaryHues { get; }

	public IList<Hue> SecondaryHues { get; }

	public int ExemplarHueIndex => Math.Min(5, PrimaryHues.Count - 1);

	public int SecondaryHueIndex => Math.Min(2, SecondaryHues.Count - 1);

	public Swatch(string name, IEnumerable<Hue> primaryHues, IEnumerable<Hue> secondaryHues)
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		if (primaryHues == null)
		{
			throw new ArgumentNullException("primaryHues");
		}
		if (secondaryHues == null)
		{
			throw new ArgumentNullException("secondaryHues");
		}
		List<Hue> list = primaryHues.ToList();
		if (list.Count == 0)
		{
			throw new ArgumentException("Non primary hues provided.", "primaryHues");
		}
		Name = name;
		PrimaryHues = list;
		List<Hue> list2 = (List<Hue>)(SecondaryHues = secondaryHues.ToList());
		ExemplarHue = list[ExemplarHueIndex];
		if (SecondaryHueIndex >= 0 && SecondaryHueIndex < list2.Count)
		{
			SecondaryExemplarHue = list2[SecondaryHueIndex];
		}
	}

	public override string ToString()
	{
		return Name;
	}
}
