namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter | AttributeTargets.ReturnValue, AllowMultiple = true, Inherited = false)]
internal sealed class _003C8e812d1d_002Df6ce_002D4119_002Db55c_002D122aec97241b_003ENotNullIfNotNullAttribute : Attribute
{
	public string ParameterName { get; }

	public _003C8e812d1d_002Df6ce_002D4119_002Db55c_002D122aec97241b_003ENotNullIfNotNullAttribute(string parameterName)
	{
		ParameterName = parameterName;
	}
}
