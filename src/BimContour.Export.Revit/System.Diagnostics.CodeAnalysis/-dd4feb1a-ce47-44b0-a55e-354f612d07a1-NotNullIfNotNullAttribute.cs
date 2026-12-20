namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter | AttributeTargets.ReturnValue, AllowMultiple = true, Inherited = false)]
internal sealed class _003Cdd4feb1a_002Dce47_002D44b0_002Da55e_002D354f612d07a1_003ENotNullIfNotNullAttribute : Attribute
{
	public string ParameterName { get; }

	public _003Cdd4feb1a_002Dce47_002D44b0_002Da55e_002D354f612d07a1_003ENotNullIfNotNullAttribute(string parameterName)
	{
		ParameterName = parameterName;
	}
}
