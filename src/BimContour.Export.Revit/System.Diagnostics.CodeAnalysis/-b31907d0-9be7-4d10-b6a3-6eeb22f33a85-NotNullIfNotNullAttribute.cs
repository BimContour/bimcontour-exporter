namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter | AttributeTargets.ReturnValue, AllowMultiple = true, Inherited = false)]
internal sealed class _003Cb31907d0_002D9be7_002D4d10_002Db6a3_002D6eeb22f33a85_003ENotNullIfNotNullAttribute : Attribute
{
	public string ParameterName { get; }

	public _003Cb31907d0_002D9be7_002D4d10_002Db6a3_002D6eeb22f33a85_003ENotNullIfNotNullAttribute(string parameterName)
	{
		ParameterName = parameterName;
	}
}
