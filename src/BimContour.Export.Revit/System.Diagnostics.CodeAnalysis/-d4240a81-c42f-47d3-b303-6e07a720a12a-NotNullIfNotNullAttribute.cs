namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter | AttributeTargets.ReturnValue, AllowMultiple = true, Inherited = false)]
internal sealed class _003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003ENotNullIfNotNullAttribute : Attribute
{
	public string ParameterName { get; }

	public _003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003ENotNullIfNotNullAttribute(string parameterName)
	{
		ParameterName = parameterName;
	}
}
