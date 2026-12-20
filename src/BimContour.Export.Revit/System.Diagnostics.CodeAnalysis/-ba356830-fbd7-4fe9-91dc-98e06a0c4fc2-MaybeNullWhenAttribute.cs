namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Parameter, Inherited = false)]
internal sealed class _003Cba356830_002Dfbd7_002D4fe9_002D91dc_002D98e06a0c4fc2_003EMaybeNullWhenAttribute : Attribute
{
	public bool ReturnValue { get; }

	public _003Cba356830_002Dfbd7_002D4fe9_002D91dc_002D98e06a0c4fc2_003EMaybeNullWhenAttribute(bool returnValue)
	{
		ReturnValue = returnValue;
	}
}
