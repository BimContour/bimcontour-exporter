using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace System.Linq.Dynamic.Core.Validation;

[DebuggerStepThrough]
internal static class Check
{
	private const string ParsingConfigError = "The ParsingConfig should be provided as first argument to this method.";

	public static object?[]? Args(object?[]? args, [_003Ccbb5345e_002Dab4e_002D44de_002Db9ce_002D35d4e4c2be92_003ECallerArgumentExpression("args")] string? parameterName = null)
	{
		if (args != null && args.Any((object a) => a is ParsingConfig))
		{
			throw new ArgumentException("The ParsingConfig should be provided as first argument to this method.", parameterName);
		}
		return args;
	}

	public static T Condition<T>(T value, Predicate<T> predicate, [_003Ccbb5345e_002Dab4e_002D44de_002Db9ce_002D35d4e4c2be92_003ECallerArgumentExpression("value")] string? parameterName = null)
	{
		NotNull(predicate, "predicate");
		if (!predicate(value))
		{
			NotNullOrEmpty(parameterName, "parameterName");
			throw new ArgumentOutOfRangeException(parameterName);
		}
		return value;
	}

	public static T NotNull<T>(T value, [_003Ccbb5345e_002Dab4e_002D44de_002Db9ce_002D35d4e4c2be92_003ECallerArgumentExpression("value")] string? parameterName = null)
	{
		if (value == null)
		{
			NotNullOrEmpty(parameterName, "parameterName");
			throw new ArgumentNullException(parameterName);
		}
		return value;
	}

	public static T NotNull<T>(T value, string parameterName, string propertyName)
	{
		if (value == null)
		{
			NotNullOrEmpty(parameterName, "parameterName");
			NotNullOrEmpty(propertyName, "propertyName");
			throw new ArgumentException(CoreStrings.ArgumentPropertyNull(propertyName, parameterName));
		}
		return value;
	}

	public static IEnumerable<T> NotNullOrEmpty<T>(IEnumerable<T> value, [_003Ccbb5345e_002Dab4e_002D44de_002Db9ce_002D35d4e4c2be92_003ECallerArgumentExpression("value")] string? parameterName = null)
	{
		IEnumerable<T> enumerable = NotNull(value, parameterName);
		if (!enumerable.Any())
		{
			NotNullOrEmpty(parameterName, "parameterName");
			throw new ArgumentException(CoreStrings.CollectionArgumentIsEmpty(parameterName));
		}
		return enumerable;
	}

	public static string NotEmpty(string? value, [_003Ccbb5345e_002Dab4e_002D44de_002Db9ce_002D35d4e4c2be92_003ECallerArgumentExpression("value")] string? parameterName = null)
	{
		return NotNullOrWhiteSpace(value, parameterName);
	}

	public static string NotNullOrEmpty(string? value, [_003Ccbb5345e_002Dab4e_002D44de_002Db9ce_002D35d4e4c2be92_003ECallerArgumentExpression("value")] string? parameterName = null)
	{
		if (value == null)
		{
			NotNullOrEmpty(parameterName, "parameterName");
			throw new ArgumentNullException(parameterName);
		}
		if (string.IsNullOrEmpty(value))
		{
			throw new ArgumentException(CoreStrings.ArgumentIsEmpty(parameterName));
		}
		return value;
	}

	public static string NotNullOrWhiteSpace(string? value, [_003Ccbb5345e_002Dab4e_002D44de_002Db9ce_002D35d4e4c2be92_003ECallerArgumentExpression("value")] string? parameterName = null)
	{
		if (value == null)
		{
			NotNullOrEmpty(parameterName, "parameterName");
			throw new ArgumentNullException(parameterName);
		}
		if (StringExtensions.IsNullOrWhiteSpace(value))
		{
			throw new ArgumentException(CoreStrings.ArgumentIsEmpty(parameterName));
		}
		return value;
	}

	public static IEnumerable<T> HasNoNulls<T>(IEnumerable<T> value, [_003Ccbb5345e_002Dab4e_002D44de_002Db9ce_002D35d4e4c2be92_003ECallerArgumentExpression("value")] string? parameterName = null)
	{
		if (value == null)
		{
			NotNullOrEmpty(parameterName, "parameterName");
			throw new ArgumentNullException(parameterName);
		}
		if (value.Any((T v) => v == null))
		{
			NotNullOrEmpty(parameterName, "parameterName");
			throw new ArgumentException(parameterName);
		}
		return value;
	}
}
