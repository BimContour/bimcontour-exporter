using System;

namespace Microsoft.Extensions.FileSystemGlobbing.Util;

internal static class StringComparisonHelper
{
	public static StringComparer GetStringComparer(StringComparison comparisonType)
	{
		return comparisonType switch
		{
			StringComparison.CurrentCulture => StringComparer.CurrentCulture, 
			StringComparison.CurrentCultureIgnoreCase => StringComparer.CurrentCultureIgnoreCase, 
			StringComparison.Ordinal => StringComparer.Ordinal, 
			StringComparison.OrdinalIgnoreCase => StringComparer.OrdinalIgnoreCase, 
			StringComparison.InvariantCulture => StringComparer.InvariantCulture, 
			StringComparison.InvariantCultureIgnoreCase => StringComparer.InvariantCultureIgnoreCase, 
			_ => throw new InvalidOperationException(_003C9b4d879f_002Db961_002D4513_002Db276_002D2ce224b47007_003ESR.Format(_003C9b4d879f_002Db961_002D4513_002Db276_002D2ce224b47007_003ESR.UnexpectedStringComparisonType, comparisonType)), 
		};
	}
}
