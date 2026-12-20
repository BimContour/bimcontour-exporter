namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Parameter, Inherited = false)]
internal sealed class _003Cbcf44cab_002D4ef0_002D4720_002Dbb0d_002D459ee7394271_003ENotNullWhenAttribute : Attribute
{
	public bool ReturnValue { get; }

	public _003Cbcf44cab_002D4ef0_002D4720_002Dbb0d_002D459ee7394271_003ENotNullWhenAttribute(bool returnValue)
	{
		ReturnValue = returnValue;
	}
}
