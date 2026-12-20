namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter | AttributeTargets.ReturnValue, AllowMultiple = true, Inherited = false)]
[ExcludeFromCodeCoverage]
internal sealed class _003Cf7ebd069_002D2166_002D4a7c_002Da842_002D38698e076303_003ENotNullIfNotNullAttribute : Attribute
{
	public string ParameterName { get; }

	public _003Cf7ebd069_002D2166_002D4a7c_002Da842_002D38698e076303_003ENotNullIfNotNullAttribute(string parameterName)
	{
		ParameterName = parameterName;
	}
}
