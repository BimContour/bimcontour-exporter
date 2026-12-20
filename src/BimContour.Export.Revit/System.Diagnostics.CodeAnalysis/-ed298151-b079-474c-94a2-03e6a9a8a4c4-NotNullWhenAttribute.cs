namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Parameter, Inherited = false)]
internal sealed class _003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ENotNullWhenAttribute : Attribute
{
	public bool ReturnValue { get; }

	public _003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ENotNullWhenAttribute(bool returnValue)
	{
		ReturnValue = returnValue;
	}
}
