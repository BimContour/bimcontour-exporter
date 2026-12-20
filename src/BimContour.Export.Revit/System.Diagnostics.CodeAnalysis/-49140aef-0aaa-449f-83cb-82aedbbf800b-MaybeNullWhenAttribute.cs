namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Parameter, Inherited = false)]
internal sealed class _003C49140aef_002D0aaa_002D449f_002D83cb_002D82aedbbf800b_003EMaybeNullWhenAttribute : Attribute
{
	public bool ReturnValue { get; }

	public _003C49140aef_002D0aaa_002D449f_002D83cb_002D82aedbbf800b_003EMaybeNullWhenAttribute(bool returnValue)
	{
		ReturnValue = returnValue;
	}
}
