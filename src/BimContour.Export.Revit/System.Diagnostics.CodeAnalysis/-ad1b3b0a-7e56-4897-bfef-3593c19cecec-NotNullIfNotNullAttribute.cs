namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter | AttributeTargets.ReturnValue, AllowMultiple = true, Inherited = false)]
internal sealed class _003Cad1b3b0a_002D7e56_002D4897_002Dbfef_002D3593c19cecec_003ENotNullIfNotNullAttribute : Attribute
{
	public string ParameterName { get; }

	public _003Cad1b3b0a_002D7e56_002D4897_002Dbfef_002D3593c19cecec_003ENotNullIfNotNullAttribute(string parameterName)
	{
		ParameterName = parameterName;
	}
}
