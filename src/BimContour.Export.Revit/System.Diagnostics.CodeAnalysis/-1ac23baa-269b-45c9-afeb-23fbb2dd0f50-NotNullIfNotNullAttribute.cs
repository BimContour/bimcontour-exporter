namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter | AttributeTargets.ReturnValue, AllowMultiple = true, Inherited = false)]
internal sealed class _003C1ac23baa_002D269b_002D45c9_002Dafeb_002D23fbb2dd0f50_003ENotNullIfNotNullAttribute : Attribute
{
	public string ParameterName { get; }

	public _003C1ac23baa_002D269b_002D45c9_002Dafeb_002D23fbb2dd0f50_003ENotNullIfNotNullAttribute(string parameterName)
	{
		ParameterName = parameterName;
	}
}
