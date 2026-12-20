namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Parameter, Inherited = false)]
internal sealed class _003C6b84e14c_002De187_002D4da2_002D8f3a_002D954008d2d709_003EMaybeNullWhenAttribute : Attribute
{
	public bool ReturnValue { get; }

	public _003C6b84e14c_002De187_002D4da2_002D8f3a_002D954008d2d709_003EMaybeNullWhenAttribute(bool returnValue)
	{
		ReturnValue = returnValue;
	}
}
