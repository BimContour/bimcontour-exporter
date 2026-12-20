namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter | AttributeTargets.ReturnValue, AllowMultiple = true, Inherited = false)]
internal sealed class _003Cdb4730a4_002D3c9c_002D409e_002D92ac_002Db48c07ded52a_003ENotNullIfNotNullAttribute : Attribute
{
	public string ParameterName { get; }

	public _003Cdb4730a4_002D3c9c_002D409e_002D92ac_002Db48c07ded52a_003ENotNullIfNotNullAttribute(string parameterName)
	{
		ParameterName = parameterName;
	}
}
