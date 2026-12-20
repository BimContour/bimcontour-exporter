namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter | AttributeTargets.ReturnValue, AllowMultiple = true, Inherited = false)]
internal sealed class _003C6a6fd3db_002Dcae4_002D427d_002D846d_002D773a78ce52f7_003ENotNullIfNotNullAttribute : Attribute
{
	public string ParameterName { get; }

	public _003C6a6fd3db_002Dcae4_002D427d_002D846d_002D773a78ce52f7_003ENotNullIfNotNullAttribute(string parameterName)
	{
		ParameterName = parameterName;
	}
}
