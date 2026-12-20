namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Parameter, Inherited = false)]
internal sealed class _003C1ac23baa_002D269b_002D45c9_002Dafeb_002D23fbb2dd0f50_003EMaybeNullWhenAttribute : Attribute
{
	public bool ReturnValue { get; }

	public _003C1ac23baa_002D269b_002D45c9_002Dafeb_002D23fbb2dd0f50_003EMaybeNullWhenAttribute(bool returnValue)
	{
		ReturnValue = returnValue;
	}
}
