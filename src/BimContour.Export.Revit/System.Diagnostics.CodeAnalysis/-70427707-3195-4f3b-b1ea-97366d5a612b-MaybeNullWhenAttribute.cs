namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Parameter, Inherited = false)]
internal sealed class _003C70427707_002D3195_002D4f3b_002Db1ea_002D97366d5a612b_003EMaybeNullWhenAttribute : Attribute
{
	public bool ReturnValue { get; }

	public _003C70427707_002D3195_002D4f3b_002Db1ea_002D97366d5a612b_003EMaybeNullWhenAttribute(bool returnValue)
	{
		ReturnValue = returnValue;
	}
}
