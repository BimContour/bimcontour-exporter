namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Parameter, Inherited = false)]
internal sealed class _003Cca905a93_002Df6b4_002D42c2_002D9f86_002D0d68ec984b6b_003EMaybeNullWhenAttribute : Attribute
{
	public bool ReturnValue { get; }

	public _003Cca905a93_002Df6b4_002D42c2_002D9f86_002D0d68ec984b6b_003EMaybeNullWhenAttribute(bool returnValue)
	{
		ReturnValue = returnValue;
	}
}
