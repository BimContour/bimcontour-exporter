namespace BimContour.Export.Revit.Utils;

public static class CompanyNameDisplay
{
	public const int ComboBoxMaxLength = 150;

	public static string Truncate(string name, int maxLength)
	{
		if (string.IsNullOrEmpty(name) || maxLength <= 0)
		{
			return name ?? string.Empty;
		}
		if (name.Length <= maxLength)
		{
			return name;
		}
		return name.Substring(0, maxLength) + "...";
	}

	public static string TruncateForRibbon(string companyName, string email)
	{
		int num = (email?.Length ?? 0) - 3;
		if (num < 1)
		{
			num = 1;
		}
		return Truncate(companyName, num);
	}
}
