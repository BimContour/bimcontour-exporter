namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter | AttributeTargets.ReturnValue, AllowMultiple = true, Inherited = false)]
internal sealed class _003Ce74032c8_002D0baa_002D4678_002D9960_002D75806a80a654_003ENotNullIfNotNullAttribute : Attribute
{
	public string ParameterName { get; }

	public _003Ce74032c8_002D0baa_002D4678_002D9960_002D75806a80a654_003ENotNullIfNotNullAttribute(string parameterName)
	{
		ParameterName = parameterName;
	}
}
