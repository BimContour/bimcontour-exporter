using System;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.Serialization;

namespace Microsoft.Extensions.Internal;

internal static class _003Ca58909f3_002D3696_002D4ae5_002Da8a3_002D56fa16cf9d90_003EParameterDefaultValue
{
	public static bool TryGetDefaultValue(ParameterInfo parameter, out object? defaultValue)
	{
		bool flag = CheckHasDefaultValue(parameter, out var tryToGetDefaultValue);
		defaultValue = null;
		if (flag)
		{
			if (tryToGetDefaultValue)
			{
				defaultValue = parameter.DefaultValue;
			}
			bool flag2 = parameter.ParameterType.IsGenericType && parameter.ParameterType.GetGenericTypeDefinition() == typeof(Nullable<>);
			if (defaultValue == null && parameter.ParameterType.IsValueType && !flag2)
			{
				defaultValue = CreateValueType(parameter.ParameterType);
			}
			if ((defaultValue != null) & flag2)
			{
				Type underlyingType = Nullable.GetUnderlyingType(parameter.ParameterType);
				if (underlyingType != null && underlyingType.IsEnum)
				{
					defaultValue = Enum.ToObject(underlyingType, defaultValue);
				}
			}
		}
		return flag;
		[_003Ca58909f3_002D3696_002D4ae5_002Da8a3_002D56fa16cf9d90_003EUnconditionalSuppressMessage("ReflectionAnalysis", "IL2067:UnrecognizedReflectionPattern", Justification = "CreateValueType is only called on a ValueType. You can always create an instance of a ValueType.")]
		static object? CreateValueType(Type t)
		{
			return FormatterServices.GetUninitializedObject(t);
		}
	}

	public static bool CheckHasDefaultValue(ParameterInfo parameter, out bool tryToGetDefaultValue)
	{
		tryToGetDefaultValue = true;
		try
		{
			return parameter.HasDefaultValue;
		}
		catch (FormatException) when (parameter.ParameterType == typeof(DateTime))
		{
			tryToGetDefaultValue = false;
			return true;
		}
	}
}
