namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter | AttributeTargets.ReturnValue, AllowMultiple = true, Inherited = false)]
internal sealed class _003C1697cecc_002D217b_002D4905_002D90e3_002De9d8fab9c9d0_003ENotNullIfNotNullAttribute : Attribute
{
	public string ParameterName { get; }

	public _003C1697cecc_002D217b_002D4905_002D90e3_002De9d8fab9c9d0_003ENotNullIfNotNullAttribute(string parameterName)
	{
		ParameterName = parameterName;
	}
}
