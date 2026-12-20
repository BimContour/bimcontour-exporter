namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter | AttributeTargets.ReturnValue, AllowMultiple = true, Inherited = false)]
internal sealed class _003C5d5fe6bf_002Dc7c1_002D4a84_002Da071_002Dc3f0d7110960_003ENotNullIfNotNullAttribute : Attribute
{
	public string ParameterName { get; }

	public _003C5d5fe6bf_002Dc7c1_002D4a84_002Da071_002Dc3f0d7110960_003ENotNullIfNotNullAttribute(string parameterName)
	{
		ParameterName = parameterName;
	}
}
