namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter | AttributeTargets.ReturnValue, AllowMultiple = true, Inherited = false)]
internal sealed class _003Cd263fb95_002Dbbd1_002D4f65_002Da5b1_002D3fa6f149fde0_003ENotNullIfNotNullAttribute : Attribute
{
	public string ParameterName { get; }

	public _003Cd263fb95_002Dbbd1_002D4f65_002Da5b1_002D3fa6f149fde0_003ENotNullIfNotNullAttribute(string parameterName)
	{
		ParameterName = parameterName;
	}
}
