namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Parameter, Inherited = false)]
internal sealed class _003C1781be1d_002D0c6c_002D4ed8_002Dbc91_002Dd30d80b60cb3_003EMaybeNullWhenAttribute : Attribute
{
	public bool ReturnValue { get; }

	public _003C1781be1d_002D0c6c_002D4ed8_002Dbc91_002Dd30d80b60cb3_003EMaybeNullWhenAttribute(bool returnValue)
	{
		ReturnValue = returnValue;
	}
}
