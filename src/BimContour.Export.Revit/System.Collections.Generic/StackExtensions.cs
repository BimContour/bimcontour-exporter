using System.Diagnostics.CodeAnalysis;

namespace System.Collections.Generic;

internal static class StackExtensions
{
	public static bool TryPeek<T>(this Stack<T> stack, [_003C827fbed1_002Def98_002D4bbe_002D9fdd_002Daec5b94fa338_003EMaybeNullWhen(false)] out T result)
	{
		if (stack.Count > 0)
		{
			result = stack.Peek();
			return true;
		}
		result = default;
		return false;
	}

	public static bool TryPop<T>(this Stack<T> stack, [_003C827fbed1_002Def98_002D4bbe_002D9fdd_002Daec5b94fa338_003EMaybeNullWhen(false)] out T result)
	{
		if (stack.Count > 0)
		{
			result = stack.Pop();
			return true;
		}
		result = default;
		return false;
	}
}
