namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter | AttributeTargets.ReturnValue, AllowMultiple = true, Inherited = false)]
internal sealed class _003Cbe2efced_002Dc1f0_002D43ad_002Dae8e_002Dc13e1e8d2a9a_003ENotNullIfNotNullAttribute : Attribute
{
	public string ParameterName { get; }

	public _003Cbe2efced_002Dc1f0_002D43ad_002Dae8e_002Dc13e1e8d2a9a_003ENotNullIfNotNullAttribute(string parameterName)
	{
		ParameterName = parameterName;
	}
}
