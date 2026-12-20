namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter | AttributeTargets.ReturnValue, AllowMultiple = true, Inherited = false)]
internal sealed class _003C84867523_002D4b3d_002D402b_002D8cb4_002Dae66d1ed8bd4_003ENotNullIfNotNullAttribute : Attribute
{
	public string ParameterName { get; }

	public _003C84867523_002D4b3d_002D402b_002D8cb4_002Dae66d1ed8bd4_003ENotNullIfNotNullAttribute(string parameterName)
	{
		ParameterName = parameterName;
	}
}
