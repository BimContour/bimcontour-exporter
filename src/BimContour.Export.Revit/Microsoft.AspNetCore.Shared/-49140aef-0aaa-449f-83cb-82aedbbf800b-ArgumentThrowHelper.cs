using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace Microsoft.AspNetCore.Shared;

internal static class _003C49140aef_002D0aaa_002D449f_002D83cb_002D82aedbbf800b_003EArgumentThrowHelper
{
	public static void ThrowIfNullOrEmpty([_003C49140aef_002D0aaa_002D449f_002D83cb_002D82aedbbf800b_003ENotNull] string? argument, [_003C49140aef_002D0aaa_002D449f_002D83cb_002D82aedbbf800b_003ECallerArgumentExpression("argument")] string? paramName = null)
	{
		if (argument == null || argument == string.Empty)
		{
			_003C49140aef_002D0aaa_002D449f_002D83cb_002D82aedbbf800b_003EArgumentNullThrowHelper.ThrowIfNull(argument, "argument");
			Throw(paramName);
		}
	}

	[_003C49140aef_002D0aaa_002D449f_002D83cb_002D82aedbbf800b_003EDoesNotReturn]
	internal static void Throw(string? paramName)
	{
		throw new ArgumentException("The value cannot be an empty string.", paramName);
	}
}
