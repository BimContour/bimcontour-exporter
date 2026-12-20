namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Parameter, Inherited = false)]
internal sealed class _003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003EMaybeNullWhenAttribute : Attribute
{
	public bool ReturnValue { get; }

	public _003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003EMaybeNullWhenAttribute(bool returnValue)
	{
		ReturnValue = returnValue;
	}
}
