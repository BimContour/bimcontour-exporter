namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter | AttributeTargets.ReturnValue, AllowMultiple = true, Inherited = false)]
internal sealed class _003C1b7eb204_002Dfc3f_002D462b_002D9eb5_002D2e2fc79e2cfe_003ENotNullIfNotNullAttribute : Attribute
{
	public string ParameterName { get; }

	public _003C1b7eb204_002Dfc3f_002D462b_002D9eb5_002D2e2fc79e2cfe_003ENotNullIfNotNullAttribute(string parameterName)
	{
		ParameterName = parameterName;
	}
}
