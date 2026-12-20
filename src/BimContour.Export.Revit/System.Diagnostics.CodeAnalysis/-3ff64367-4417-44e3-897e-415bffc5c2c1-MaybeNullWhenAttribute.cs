namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Parameter, Inherited = false)]
internal sealed class _003C3ff64367_002D4417_002D44e3_002D897e_002D415bffc5c2c1_003EMaybeNullWhenAttribute : Attribute
{
	public bool ReturnValue { get; }

	public _003C3ff64367_002D4417_002D44e3_002D897e_002D415bffc5c2c1_003EMaybeNullWhenAttribute(bool returnValue)
	{
		ReturnValue = returnValue;
	}
}
