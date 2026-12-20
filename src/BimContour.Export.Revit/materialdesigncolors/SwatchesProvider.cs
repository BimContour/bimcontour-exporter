using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Resources;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Media;

namespace MaterialDesignColors;

internal class SwatchesProvider
{
	public IEnumerable<Swatch> Swatches { get; }

	public SwatchesProvider(Assembly assembly)
	{
		List<DictionaryEntry> list = new ResourceManager(assembly.GetName().Name + ".g", assembly).GetResourceSet(CultureInfo.CurrentUICulture, createIfNotExists: true, tryParents: true)?.OfType<DictionaryEntry>().ToList();
		string assemblyName = assembly.GetName().Name;
		Regex regex = new Regex("^themes\\/materialdesigncolor\\.(?<name>[a-z]+)\\.(?<type>primary|secondary)\\.baml$");
		Swatches = (IEnumerable<Swatch>)(((object)list?.Select((DictionaryEntry x) => new
		{
			key = x.Key.ToString(),
			match = regex.Match(x.Key.ToString() ?? "")
		}).Where(x => x.match.Success && x.match.Groups["name"].Value != "black").GroupBy(x => x.match.Groups["name"].Value)
			.Select(x => CreateSwatch(x.Key, Read(assemblyName, x.SingleOrDefault(y => y.match.Groups["type"].Value == "primary")?.key), Read(assemblyName, x.SingleOrDefault(y => y.match.Groups["type"].Value == "secondary")?.key)))
			.ToList()) ?? ((object)new Swatch[0]));
	}

	public SwatchesProvider()
		: this(Assembly.GetExecutingAssembly())
	{
	}

	private static Swatch CreateSwatch(string name, ResourceDictionary? primaryDictionary, ResourceDictionary? secondaryDictionary)
	{
		return new Swatch(name, GetHues(primaryDictionary), GetHues(secondaryDictionary));
		static Hue GetHue(ResourceDictionary dictionary, DictionaryEntry entry)
		{
			if (!(entry.Value is Color color))
			{
				throw new InvalidOperationException(string.Format("Entry {0} was not of type {1}", entry.Key, "Color"));
			}
			string foregroundKey = entry.Key?.ToString() + "Foreground";
			if (!(dictionary.OfType<DictionaryEntry>().Single((DictionaryEntry de) => string.Equals(de.Key.ToString(), foregroundKey, StringComparison.Ordinal)).Value is Color foreground))
			{
				throw new InvalidOperationException("Entry " + foregroundKey + " was not of type Color");
			}
			return new Hue(entry.Key?.ToString() ?? "", color, foreground);
		}
		static List<Hue> GetHues(ResourceDictionary? resourceDictionary)
		{
			List<Hue> list = new List<Hue>();
			if (resourceDictionary != null)
			{
				foreach (DictionaryEntry item in from de in resourceDictionary.OfType<DictionaryEntry>()
					orderby de.Key
					where !(de.Key.ToString() ?? "").EndsWith("Foreground", StringComparison.Ordinal)
					select de)
				{
					list.Add(GetHue(resourceDictionary, item));
				}
			}
			return list;
		}
	}

	private static ResourceDictionary? Read(string? assemblyName, string? path)
	{
		if (assemblyName == null || path == null)
		{
			return null;
		}
		return (ResourceDictionary)Application.LoadComponent(new Uri("/" + assemblyName + ";component/" + path.Replace(".baml", ".xaml"), UriKind.RelativeOrAbsolute));
	}
}
