namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter | AttributeTargets.ReturnValue, AllowMultiple = true, Inherited = false)]
internal sealed class _003C49140aef_002D0aaa_002D449f_002D83cb_002D82aedbbf800b_003ENotNullIfNotNullAttribute : Attribute
{
	public string ParameterName { get; }

	public _003C49140aef_002D0aaa_002D449f_002D83cb_002D82aedbbf800b_003ENotNullIfNotNullAttribute(string parameterName)
	{
		ParameterName = parameterName;
	}
}
