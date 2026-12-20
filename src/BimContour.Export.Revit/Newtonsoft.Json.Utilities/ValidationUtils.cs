using System;
using System.Diagnostics.CodeAnalysis;

namespace Newtonsoft.Json.Utilities;

internal static class ValidationUtils
{
	public static void ArgumentNotNull([_003C8b49fe53_002D8c3d_002D48f9_002Db341_002Dcaeedeff32a2_003ENotNull] object? value, string parameterName)
	{
		if (value == null)
		{
			throw new ArgumentNullException(parameterName);
		}
	}
}
