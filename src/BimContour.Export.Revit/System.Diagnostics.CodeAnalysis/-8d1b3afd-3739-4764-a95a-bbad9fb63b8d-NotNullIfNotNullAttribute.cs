namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter | AttributeTargets.ReturnValue, AllowMultiple = true, Inherited = false)]
internal sealed class _003C8d1b3afd_002D3739_002D4764_002Da95a_002Dbbad9fb63b8d_003ENotNullIfNotNullAttribute : Attribute
{
	public string ParameterName { get; }

	public _003C8d1b3afd_002D3739_002D4764_002Da95a_002Dbbad9fb63b8d_003ENotNullIfNotNullAttribute(string parameterName)
	{
		ParameterName = parameterName;
	}
}
