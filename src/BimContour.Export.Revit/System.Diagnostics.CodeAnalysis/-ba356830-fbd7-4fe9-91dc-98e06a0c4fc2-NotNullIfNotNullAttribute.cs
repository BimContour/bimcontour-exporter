namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter | AttributeTargets.ReturnValue, AllowMultiple = true, Inherited = false)]
internal sealed class _003Cba356830_002Dfbd7_002D4fe9_002D91dc_002D98e06a0c4fc2_003ENotNullIfNotNullAttribute : Attribute
{
	public string ParameterName { get; }

	public _003Cba356830_002Dfbd7_002D4fe9_002D91dc_002D98e06a0c4fc2_003ENotNullIfNotNullAttribute(string parameterName)
	{
		ParameterName = parameterName;
	}
}
