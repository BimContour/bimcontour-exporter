namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Parameter, Inherited = false)]
internal sealed class _003C9b4d879f_002Db961_002D4513_002Db276_002D2ce224b47007_003EMaybeNullWhenAttribute : Attribute
{
	public bool ReturnValue { get; }

	public _003C9b4d879f_002Db961_002D4513_002Db276_002D2ce224b47007_003EMaybeNullWhenAttribute(bool returnValue)
	{
		ReturnValue = returnValue;
	}
}
