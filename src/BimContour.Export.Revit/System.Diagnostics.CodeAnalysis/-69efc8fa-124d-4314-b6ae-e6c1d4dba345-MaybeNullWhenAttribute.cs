namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Parameter, Inherited = false)]
internal sealed class _003C69efc8fa_002D124d_002D4314_002Db6ae_002De6c1d4dba345_003EMaybeNullWhenAttribute : Attribute
{
	public bool ReturnValue { get; }

	public _003C69efc8fa_002D124d_002D4314_002Db6ae_002De6c1d4dba345_003EMaybeNullWhenAttribute(bool returnValue)
	{
		ReturnValue = returnValue;
	}
}
