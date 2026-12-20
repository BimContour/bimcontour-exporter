namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter | AttributeTargets.ReturnValue, AllowMultiple = true, Inherited = false)]
internal sealed class _003C9b4d879f_002Db961_002D4513_002Db276_002D2ce224b47007_003ENotNullIfNotNullAttribute : Attribute
{
	public string ParameterName { get; }

	public _003C9b4d879f_002Db961_002D4513_002Db276_002D2ce224b47007_003ENotNullIfNotNullAttribute(string parameterName)
	{
		ParameterName = parameterName;
	}
}
