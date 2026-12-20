namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter | AttributeTargets.ReturnValue, AllowMultiple = true, Inherited = false)]
internal sealed class _003Cca905a93_002Df6b4_002D42c2_002D9f86_002D0d68ec984b6b_003ENotNullIfNotNullAttribute : Attribute
{
	public string ParameterName { get; }

	public _003Cca905a93_002Df6b4_002D42c2_002D9f86_002D0d68ec984b6b_003ENotNullIfNotNullAttribute(string parameterName)
	{
		ParameterName = parameterName;
	}
}
