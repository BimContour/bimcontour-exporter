namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter | AttributeTargets.ReturnValue, AllowMultiple = true, Inherited = false)]
internal sealed class _003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ENotNullIfNotNullAttribute : Attribute
{
	public string ParameterName { get; }

	public _003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ENotNullIfNotNullAttribute(string parameterName)
	{
		ParameterName = parameterName;
	}
}
