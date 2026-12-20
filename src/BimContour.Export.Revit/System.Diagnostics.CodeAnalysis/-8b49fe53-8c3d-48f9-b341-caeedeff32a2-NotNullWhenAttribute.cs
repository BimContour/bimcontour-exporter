namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Parameter, AllowMultiple = false)]
internal sealed class _003C8b49fe53_002D8c3d_002D48f9_002Db341_002Dcaeedeff32a2_003ENotNullWhenAttribute : Attribute
{
	public bool ReturnValue { get; }

	public _003C8b49fe53_002D8c3d_002D48f9_002Db341_002Dcaeedeff32a2_003ENotNullWhenAttribute(bool returnValue)
	{
		ReturnValue = returnValue;
	}
}
