namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Parameter, Inherited = false)]
internal sealed class _003Ce4cd5fa3_002D43dd_002D44ac_002Daef9_002D958863ad3236_003EMaybeNullWhenAttribute : Attribute
{
	public bool ReturnValue { get; }

	public _003Ce4cd5fa3_002D43dd_002D44ac_002Daef9_002D958863ad3236_003EMaybeNullWhenAttribute(bool returnValue)
	{
		ReturnValue = returnValue;
	}
}
