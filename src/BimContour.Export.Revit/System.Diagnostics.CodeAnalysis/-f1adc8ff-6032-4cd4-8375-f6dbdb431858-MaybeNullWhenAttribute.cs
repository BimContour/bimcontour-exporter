namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Parameter, Inherited = false)]
internal sealed class _003Cf1adc8ff_002D6032_002D4cd4_002D8375_002Df6dbdb431858_003EMaybeNullWhenAttribute : Attribute
{
	public bool ReturnValue { get; }

	public _003Cf1adc8ff_002D6032_002D4cd4_002D8375_002Df6dbdb431858_003EMaybeNullWhenAttribute(bool returnValue)
	{
		ReturnValue = returnValue;
	}
}
