namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter | AttributeTargets.ReturnValue, AllowMultiple = true, Inherited = false)]
internal sealed class _003C69efc8fa_002D124d_002D4314_002Db6ae_002De6c1d4dba345_003ENotNullIfNotNullAttribute : Attribute
{
	public string ParameterName { get; }

	public _003C69efc8fa_002D124d_002D4314_002Db6ae_002De6c1d4dba345_003ENotNullIfNotNullAttribute(string parameterName)
	{
		ParameterName = parameterName;
	}
}
