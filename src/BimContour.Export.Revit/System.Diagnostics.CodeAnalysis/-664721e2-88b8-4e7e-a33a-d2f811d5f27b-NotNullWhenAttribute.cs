namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Parameter, Inherited = false)]
internal sealed class _003C664721e2_002D88b8_002D4e7e_002Da33a_002Dd2f811d5f27b_003ENotNullWhenAttribute : Attribute
{
	public bool ReturnValue { get; }

	public _003C664721e2_002D88b8_002D4e7e_002Da33a_002Dd2f811d5f27b_003ENotNullWhenAttribute(bool returnValue)
	{
		ReturnValue = returnValue;
	}
}
