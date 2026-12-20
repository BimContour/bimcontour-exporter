namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Parameter, Inherited = false)]
internal sealed class _003Cad1b3b0a_002D7e56_002D4897_002Dbfef_002D3593c19cecec_003EMaybeNullWhenAttribute : Attribute
{
	public bool ReturnValue { get; }

	public _003Cad1b3b0a_002D7e56_002D4897_002Dbfef_002D3593c19cecec_003EMaybeNullWhenAttribute(bool returnValue)
	{
		ReturnValue = returnValue;
	}
}
