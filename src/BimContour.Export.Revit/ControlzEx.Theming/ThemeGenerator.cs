using System.Collections.Generic;
using System.Diagnostics;
using System.Web.Script.Serialization;

namespace ControlzEx.Theming;

internal class ThemeGenerator
{
	public class ThemeGeneratorParameters
	{
		public Dictionary<string, string> DefaultValues { get; set; } = new Dictionary<string, string>();

		public ThemeGeneratorBaseColorScheme[] BaseColorSchemes { get; set; } = new ThemeGeneratorBaseColorScheme[0];

		public ThemeGeneratorColorScheme[] ColorSchemes { get; set; } = new ThemeGeneratorColorScheme[0];

		public AdditionalColorSchemeVariant[] AdditionalColorSchemeVariants { get; set; } = new AdditionalColorSchemeVariant[0];
	}

	[DebuggerDisplay("{Name}")]
	public class ThemeGeneratorBaseColorScheme
	{
		public string Name { get; set; } = string.Empty;

		public Dictionary<string, string> Values { get; set; } = new Dictionary<string, string>();
	}

	[DebuggerDisplay("{Name}")]
	public class AdditionalColorSchemeVariant
	{
		public string Name { get; set; } = string.Empty;

		public Dictionary<string, string> Values { get; set; } = new Dictionary<string, string>();
	}

	[DebuggerDisplay("{Name}")]
	public class ThemeGeneratorColorScheme
	{
		public string Name { get; set; } = string.Empty;

		public string ForBaseColor { get; set; } = string.Empty;

		public string ForColorSchemeVariant { get; set; } = string.Empty;

		public bool IsHighContrast { get; set; }

		public Dictionary<string, string> Values { get; set; } = new Dictionary<string, string>();
	}

	public static ThemeGenerator Current { get; set; }

	static ThemeGenerator()
	{
		Current = new ThemeGenerator();
	}

	public virtual ThemeGeneratorParameters GetParametersFromString(string input)
	{
		return new JavaScriptSerializer().Deserialize<ThemeGeneratorParameters>(input);
	}

	public virtual string GenerateColorSchemeFileContent(string templateContent, string themeName, string themeDisplayName, string baseColorScheme, string colorScheme, string alternativeColorScheme, bool isHighContrast, params Dictionary<string, string>[] valueSources)
	{
		templateContent = templateContent.Replace("{{ThemeName}}", themeName);
		templateContent = templateContent.Replace("{{ThemeDisplayName}}", themeDisplayName);
		templateContent = templateContent.Replace("{{BaseColorScheme}}", baseColorScheme);
		templateContent = templateContent.Replace("{{ColorScheme}}", colorScheme);
		templateContent = templateContent.Replace("{{AlternativeColorScheme}}", alternativeColorScheme);
		templateContent = templateContent.Replace("{{IsHighContrast}}", isHighContrast.ToString());
		foreach (Dictionary<string, string> dictionary in valueSources)
		{
			foreach (KeyValuePair<string, string> item in dictionary)
			{
				templateContent = templateContent.Replace("{{" + item.Key + "}}", item.Value);
			}
		}
		return templateContent;
	}
}
