namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter | AttributeTargets.ReturnValue, AllowMultiple = true, Inherited = false)]
internal sealed class _003C827fbed1_002Def98_002D4bbe_002D9fdd_002Daec5b94fa338_003ENotNullIfNotNullAttribute : Attribute
{
	public string ParameterName { get; }

	public _003C827fbed1_002Def98_002D4bbe_002D9fdd_002Daec5b94fa338_003ENotNullIfNotNullAttribute(string parameterName)
	{
		ParameterName = parameterName;
	}
}
