namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Parameter, Inherited = false)]
internal sealed class _003C73433066_002Dae67_002D49d4_002D8c34_002D2c59a8fccd29_003EMaybeNullWhenAttribute : Attribute
{
	public bool ReturnValue { get; }

	public _003C73433066_002Dae67_002D49d4_002D8c34_002D2c59a8fccd29_003EMaybeNullWhenAttribute(bool returnValue)
	{
		ReturnValue = returnValue;
	}
}
