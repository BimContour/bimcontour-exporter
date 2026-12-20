namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter | AttributeTargets.ReturnValue, AllowMultiple = true, Inherited = false)]
internal sealed class _003C6b84e14c_002De187_002D4da2_002D8f3a_002D954008d2d709_003ENotNullIfNotNullAttribute : Attribute
{
	public string ParameterName { get; }

	public _003C6b84e14c_002De187_002D4da2_002D8f3a_002D954008d2d709_003ENotNullIfNotNullAttribute(string parameterName)
	{
		ParameterName = parameterName;
	}
}
