namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter | AttributeTargets.ReturnValue, AllowMultiple = true, Inherited = false)]
internal sealed class _003Cd37e1eb3_002Dcee9_002D4b5b_002Dbadf_002De257b42bbaed_003ENotNullIfNotNullAttribute : Attribute
{
	public string ParameterName { get; }

	public _003Cd37e1eb3_002Dcee9_002D4b5b_002Dbadf_002De257b42bbaed_003ENotNullIfNotNullAttribute(string parameterName)
	{
		ParameterName = parameterName;
	}
}
