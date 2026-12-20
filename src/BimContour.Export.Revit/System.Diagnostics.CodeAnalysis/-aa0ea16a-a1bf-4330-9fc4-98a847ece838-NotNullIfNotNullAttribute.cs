namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter | AttributeTargets.ReturnValue, AllowMultiple = true, Inherited = false)]
internal sealed class _003Caa0ea16a_002Da1bf_002D4330_002D9fc4_002D98a847ece838_003ENotNullIfNotNullAttribute : Attribute
{
	public string ParameterName { get; }

	public _003Caa0ea16a_002Da1bf_002D4330_002D9fc4_002D98a847ece838_003ENotNullIfNotNullAttribute(string parameterName)
	{
		ParameterName = parameterName;
	}
}
