namespace System.Linq.Dynamic.Core.Util;

internal static class RuntimeInformationUtils
{
	public static bool IsBlazorWASM;

	static RuntimeInformationUtils()
	{
		IsBlazorWASM = false;
	}
}
