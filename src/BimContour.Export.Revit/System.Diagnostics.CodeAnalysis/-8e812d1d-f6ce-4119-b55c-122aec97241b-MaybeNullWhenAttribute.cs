namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Parameter, Inherited = false)]
internal sealed class _003C8e812d1d_002Df6ce_002D4119_002Db55c_002D122aec97241b_003EMaybeNullWhenAttribute : Attribute
{
	public bool ReturnValue { get; }

	public _003C8e812d1d_002Df6ce_002D4119_002Db55c_002D122aec97241b_003EMaybeNullWhenAttribute(bool returnValue)
	{
		ReturnValue = returnValue;
	}
}
