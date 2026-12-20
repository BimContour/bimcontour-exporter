namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Parameter)]
[DebuggerNonUserCode]
internal sealed class _003Ccbb5345e_002Dab4e_002D44de_002Db9ce_002D35d4e4c2be92_003ENotNullWhenAttribute : Attribute
{
	public bool ReturnValue { get; }

	public _003Ccbb5345e_002Dab4e_002D44de_002Db9ce_002D35d4e4c2be92_003ENotNullWhenAttribute(bool returnValue)
	{
		ReturnValue = returnValue;
	}
}
