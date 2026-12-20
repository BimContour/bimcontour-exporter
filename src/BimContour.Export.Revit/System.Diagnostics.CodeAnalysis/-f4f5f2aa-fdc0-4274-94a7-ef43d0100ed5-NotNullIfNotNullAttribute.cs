namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter | AttributeTargets.ReturnValue, AllowMultiple = true, Inherited = false)]
internal sealed class _003Cf4f5f2aa_002Dfdc0_002D4274_002D94a7_002Def43d0100ed5_003ENotNullIfNotNullAttribute : Attribute
{
	public string ParameterName { get; }

	public _003Cf4f5f2aa_002Dfdc0_002D4274_002D94a7_002Def43d0100ed5_003ENotNullIfNotNullAttribute(string parameterName)
	{
		ParameterName = parameterName;
	}
}
