using System.Diagnostics.CodeAnalysis;

namespace System.Runtime.CompilerServices;

[AttributeUsage(AttributeTargets.Parameter, AllowMultiple = false, Inherited = false)]
[ExcludeFromCodeCoverage]
internal sealed class _003Cf7ebd069_002D2166_002D4a7c_002Da842_002D38698e076303_003ECallerArgumentExpressionAttribute : Attribute
{
	public string ParameterName { get; }

	public _003Cf7ebd069_002D2166_002D4a7c_002Da842_002D38698e076303_003ECallerArgumentExpressionAttribute(string parameterName)
	{
		ParameterName = parameterName;
	}
}
