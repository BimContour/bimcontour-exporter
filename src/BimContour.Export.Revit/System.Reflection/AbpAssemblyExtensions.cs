using System.Diagnostics;

namespace System.Reflection;

internal static class AbpAssemblyExtensions
{
	public static string GetFileVersion(this Assembly assembly)
	{
		return FileVersionInfo.GetVersionInfo(assembly.Location).FileVersion;
	}
}
