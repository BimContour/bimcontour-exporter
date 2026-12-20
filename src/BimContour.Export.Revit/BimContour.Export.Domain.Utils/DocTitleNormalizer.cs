using System.Text.RegularExpressions;

namespace BimContour.Export.Domain.Utils;

public static class DocTitleNormalizer
{
	private static readonly Regex TrailingNumberSuffixRegex = new Regex("^_\\d+", RegexOptions.Compiled);

	public static string Normalize(string title, string username, bool deleteUserName, bool deleteDetached)
	{
		if (string.IsNullOrEmpty(title))
		{
			return title;
		}
		string text = "_" + username;
		if (deleteUserName && title.EndsWith(text))
		{
			title = title.Substring(0, title.Length - text.Length);
		}
		if (!deleteDetached)
		{
			return title;
		}
		string[] array = new string[2] { "_отсоединено", "_detached" };
		foreach (string text2 in array)
		{
			int num = title.IndexOf(text2);
			if (num >= 0)
			{
				int num2 = num + text2.Length;
				if (TryGetRevitCopyNumberSuffix(title, num2, text, deleteUserName, out var length))
				{
					num2 += length;
				}
				return title.Remove(num, num2 - num);
			}
		}
		return title;
	}

	private static bool TryGetRevitCopyNumberSuffix(string title, int afterDetachedIndex, string userName, bool deleteUserName, out int length)
	{
		length = 0;
		Match match = TrailingNumberSuffixRegex.Match(title.Substring(afterDetachedIndex));
		if (!match.Success)
		{
			return false;
		}
		if (match.Value == userName && !deleteUserName)
		{
			return false;
		}
		length = match.Length;
		return true;
	}
}
