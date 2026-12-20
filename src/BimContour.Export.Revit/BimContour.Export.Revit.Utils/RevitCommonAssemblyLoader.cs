using System;
using System.IO;
using System.Reflection;

namespace BimContour.Export.Revit.Utils;

internal static class RevitCommonAssemblyLoader
{
	public static Assembly LoadForRevitVersion(Assembly hostAssembly, string revitVersionNumber)
	{
		return Load(hostAssembly, ResolveAssemblyFileName(revitVersionNumber));
	}

	public static string ResolveAssemblyFileName(string revitVersionNumber)
	{
		string result = "BimContour.Export.Revit.Common2021.dll";
		if (string.IsNullOrEmpty(revitVersionNumber))
		{
			return result;
		}
		if (revitVersionNumber.Contains("2019"))
		{
			result = "BimContour.Export.Revit.Common2019.dll";
		}
		if (revitVersionNumber.Contains("2022") || revitVersionNumber.Contains("2023"))
		{
			result = "BimContour.Export.Revit.Common2022.dll";
		}
		if (revitVersionNumber.Contains("2024"))
		{
			result = "BimContour.Export.Revit.Common2024.dll";
		}
		if (revitVersionNumber.Contains("2025"))
		{
			result = "BimContour.Export.Revit.Common2025.dll";
		}
		if (revitVersionNumber.Contains("2026"))
		{
			result = "BimContour.Export.Revit.Common2026.dll";
		}
		return result;
	}

	public static Assembly Load(Assembly hostAssembly, string revitCommonAssemblyName)
	{
		if (hostAssembly == null)
		{
			throw new ArgumentNullException("hostAssembly");
		}
		if (string.IsNullOrWhiteSpace(revitCommonAssemblyName))
		{
			throw new ArgumentException("Assembly name is required.", "revitCommonAssemblyName");
		}
		string text = Path.Combine(Path.GetDirectoryName(hostAssembly.Location) ?? throw new InvalidOperationException("Cannot resolve add-in directory for Common assembly."), revitCommonAssemblyName);
		if (!File.Exists(text))
		{
			throw new FileNotFoundException("Revit Common assembly not found: '" + text + "'.", text);
		}
		return Assembly.LoadFrom(text);
	}
}
