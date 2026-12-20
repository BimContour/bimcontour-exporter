using System.Linq;
using System.Text.RegularExpressions;

namespace ControlzEx.Theming;

internal static class XamlThemeHelper
{
	public static string FixXamlReaderXmlNsIssue(string xamlContent)
	{
		if (!xamlContent.Contains("WithAssembly=\""))
		{
			return xamlContent;
		}
		MatchCollection source = Regex.Matches(xamlContent, "\\s*xmlns:(?<namespace_name>.+?)WithAssembly=(?<namespace>\".+?\")");
		foreach (Match item in source.OfType<Match>())
		{
			MatchCollection source2 = Regex.Matches(xamlContent, "\\s*xmlns:(" + item.Groups["namespace_name"].Value + ")=(?<namespace>\".+?\")");
			foreach (Match item2 in source2.OfType<Match>())
			{
				xamlContent = xamlContent.Replace(item2.Groups["namespace"].Value, item.Groups["namespace"].Value);
			}
		}
		return xamlContent;
	}
}
