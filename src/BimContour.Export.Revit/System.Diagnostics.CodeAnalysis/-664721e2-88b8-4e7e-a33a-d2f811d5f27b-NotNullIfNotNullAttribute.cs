namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter | AttributeTargets.ReturnValue, AllowMultiple = true, Inherited = false)]
internal sealed class _003C664721e2_002D88b8_002D4e7e_002Da33a_002Dd2f811d5f27b_003ENotNullIfNotNullAttribute : Attribute
{
	public string ParameterName { get; }

	public _003C664721e2_002D88b8_002D4e7e_002Da33a_002Dd2f811d5f27b_003ENotNullIfNotNullAttribute(string parameterName)
	{
		ParameterName = parameterName;
	}
}
