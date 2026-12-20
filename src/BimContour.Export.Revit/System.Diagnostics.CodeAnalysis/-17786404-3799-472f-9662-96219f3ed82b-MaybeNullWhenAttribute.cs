namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Parameter, Inherited = false)]
internal sealed class _003C17786404_002D3799_002D472f_002D9662_002D96219f3ed82b_003EMaybeNullWhenAttribute : Attribute
{
	public bool ReturnValue { get; }

	public _003C17786404_002D3799_002D472f_002D9662_002D96219f3ed82b_003EMaybeNullWhenAttribute(bool returnValue)
	{
		ReturnValue = returnValue;
	}
}
