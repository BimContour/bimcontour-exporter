using System.Linq.Expressions;

namespace System.Linq.Dynamic.Core;

internal static class ParameterExpressionHelper
{
	public static ParameterExpression CreateParameterExpression(Type type, string name, bool renameEmpty = false)
	{
		string text = name;
		if (renameEmpty && StringExtensions.IsNullOrWhiteSpace(text))
		{
			text = GenerateRandomWord();
		}
		return Expression.Parameter(type, text);
	}

	internal static string GenerateRandomWord()
	{
		return string.Concat((from c in Guid.NewGuid().ToString("N")
			select (char)(c + 17)).Take(16)).ToLower();
	}
}
