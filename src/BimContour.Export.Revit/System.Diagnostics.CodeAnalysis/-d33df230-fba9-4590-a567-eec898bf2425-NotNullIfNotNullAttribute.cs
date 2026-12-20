namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter | AttributeTargets.ReturnValue, AllowMultiple = true, Inherited = false)]
internal sealed class _003Cd33df230_002Dfba9_002D4590_002Da567_002Deec898bf2425_003ENotNullIfNotNullAttribute : Attribute
{
	public string ParameterName { get; }

	public _003Cd33df230_002Dfba9_002D4590_002Da567_002Deec898bf2425_003ENotNullIfNotNullAttribute(string parameterName)
	{
		ParameterName = parameterName;
	}
}
