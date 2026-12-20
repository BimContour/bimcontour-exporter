namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter | AttributeTargets.ReturnValue, AllowMultiple = true, Inherited = false)]
internal sealed class _003C73433066_002Dae67_002D49d4_002D8c34_002D2c59a8fccd29_003ENotNullIfNotNullAttribute : Attribute
{
	public string ParameterName { get; }

	public _003C73433066_002Dae67_002D49d4_002D8c34_002D2c59a8fccd29_003ENotNullIfNotNullAttribute(string parameterName)
	{
		ParameterName = parameterName;
	}
}
