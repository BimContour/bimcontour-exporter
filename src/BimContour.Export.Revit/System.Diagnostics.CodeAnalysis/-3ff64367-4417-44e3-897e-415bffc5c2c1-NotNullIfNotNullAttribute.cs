namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter | AttributeTargets.ReturnValue, AllowMultiple = true, Inherited = false)]
internal sealed class _003C3ff64367_002D4417_002D44e3_002D897e_002D415bffc5c2c1_003ENotNullIfNotNullAttribute : Attribute
{
	public string ParameterName { get; }

	public _003C3ff64367_002D4417_002D44e3_002D897e_002D415bffc5c2c1_003ENotNullIfNotNullAttribute(string parameterName)
	{
		ParameterName = parameterName;
	}
}
