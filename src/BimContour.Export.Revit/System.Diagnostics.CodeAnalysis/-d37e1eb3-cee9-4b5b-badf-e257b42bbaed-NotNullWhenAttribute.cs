namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Parameter, Inherited = false)]
internal sealed class _003Cd37e1eb3_002Dcee9_002D4b5b_002Dbadf_002De257b42bbaed_003ENotNullWhenAttribute : Attribute
{
	public bool ReturnValue { get; }

	public _003Cd37e1eb3_002Dcee9_002D4b5b_002Dbadf_002De257b42bbaed_003ENotNullWhenAttribute(bool returnValue)
	{
		ReturnValue = returnValue;
	}
}
