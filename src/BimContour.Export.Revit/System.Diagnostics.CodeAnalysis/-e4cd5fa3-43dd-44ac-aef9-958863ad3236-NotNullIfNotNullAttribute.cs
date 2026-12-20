namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter | AttributeTargets.ReturnValue, AllowMultiple = true, Inherited = false)]
internal sealed class _003Ce4cd5fa3_002D43dd_002D44ac_002Daef9_002D958863ad3236_003ENotNullIfNotNullAttribute : Attribute
{
	public string ParameterName { get; }

	public _003Ce4cd5fa3_002D43dd_002D44ac_002Daef9_002D958863ad3236_003ENotNullIfNotNullAttribute(string parameterName)
	{
		ParameterName = parameterName;
	}
}
