namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter | AttributeTargets.ReturnValue, AllowMultiple = true, Inherited = false)]
internal sealed class _003C17786404_002D3799_002D472f_002D9662_002D96219f3ed82b_003ENotNullIfNotNullAttribute : Attribute
{
	public string ParameterName { get; }

	public _003C17786404_002D3799_002D472f_002D9662_002D96219f3ed82b_003ENotNullIfNotNullAttribute(string parameterName)
	{
		ParameterName = parameterName;
	}
}
