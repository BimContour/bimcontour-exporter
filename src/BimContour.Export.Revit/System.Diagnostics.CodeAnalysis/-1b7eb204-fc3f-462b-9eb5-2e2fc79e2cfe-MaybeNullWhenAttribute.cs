namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Parameter, Inherited = false)]
internal sealed class _003C1b7eb204_002Dfc3f_002D462b_002D9eb5_002D2e2fc79e2cfe_003EMaybeNullWhenAttribute : Attribute
{
	public bool ReturnValue { get; }

	public _003C1b7eb204_002Dfc3f_002D462b_002D9eb5_002D2e2fc79e2cfe_003EMaybeNullWhenAttribute(bool returnValue)
	{
		ReturnValue = returnValue;
	}
}
