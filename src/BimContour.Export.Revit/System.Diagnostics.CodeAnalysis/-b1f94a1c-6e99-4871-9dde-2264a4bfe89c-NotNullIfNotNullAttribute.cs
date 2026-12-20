namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter | AttributeTargets.ReturnValue, AllowMultiple = true, Inherited = false)]
internal sealed class _003Cb1f94a1c_002D6e99_002D4871_002D9dde_002D2264a4bfe89c_003ENotNullIfNotNullAttribute : Attribute
{
	public string ParameterName { get; }

	public _003Cb1f94a1c_002D6e99_002D4871_002D9dde_002D2264a4bfe89c_003ENotNullIfNotNullAttribute(string parameterName)
	{
		ParameterName = parameterName;
	}
}
