namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter | AttributeTargets.ReturnValue, AllowMultiple = true, Inherited = false)]
internal sealed class _003C619db07c_002D491e_002D4b47_002Dbcc1_002Dbac94388a6f7_003ENotNullIfNotNullAttribute : Attribute
{
	public string ParameterName { get; }

	public _003C619db07c_002D491e_002D4b47_002Dbcc1_002Dbac94388a6f7_003ENotNullIfNotNullAttribute(string parameterName)
	{
		ParameterName = parameterName;
	}
}
