namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter | AttributeTargets.ReturnValue, AllowMultiple = true, Inherited = false)]
internal sealed class _003Ca58909f3_002D3696_002D4ae5_002Da8a3_002D56fa16cf9d90_003ENotNullIfNotNullAttribute : Attribute
{
	public string ParameterName { get; }

	public _003Ca58909f3_002D3696_002D4ae5_002Da8a3_002D56fa16cf9d90_003ENotNullIfNotNullAttribute(string parameterName)
	{
		ParameterName = parameterName;
	}
}
