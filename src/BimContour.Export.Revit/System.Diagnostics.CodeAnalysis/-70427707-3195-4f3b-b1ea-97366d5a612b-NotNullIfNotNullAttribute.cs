namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter | AttributeTargets.ReturnValue, AllowMultiple = true, Inherited = false)]
internal sealed class _003C70427707_002D3195_002D4f3b_002Db1ea_002D97366d5a612b_003ENotNullIfNotNullAttribute : Attribute
{
	public string ParameterName { get; }

	public _003C70427707_002D3195_002D4f3b_002Db1ea_002D97366d5a612b_003ENotNullIfNotNullAttribute(string parameterName)
	{
		ParameterName = parameterName;
	}
}
