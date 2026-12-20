namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter | AttributeTargets.ReturnValue, AllowMultiple = true, Inherited = false)]
internal sealed class _003Cbcf44cab_002D4ef0_002D4720_002Dbb0d_002D459ee7394271_003ENotNullIfNotNullAttribute : Attribute
{
	public string ParameterName { get; }

	public _003Cbcf44cab_002D4ef0_002D4720_002Dbb0d_002D459ee7394271_003ENotNullIfNotNullAttribute(string parameterName)
	{
		ParameterName = parameterName;
	}
}
