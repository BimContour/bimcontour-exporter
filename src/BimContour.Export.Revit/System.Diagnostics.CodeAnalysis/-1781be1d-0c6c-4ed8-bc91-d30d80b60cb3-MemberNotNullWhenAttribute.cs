namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property, Inherited = false, AllowMultiple = true)]
internal sealed class _003C1781be1d_002D0c6c_002D4ed8_002Dbc91_002Dd30d80b60cb3_003EMemberNotNullWhenAttribute : Attribute
{
	public bool ReturnValue { get; }

	public string[] Members { get; }

	public _003C1781be1d_002D0c6c_002D4ed8_002Dbc91_002Dd30d80b60cb3_003EMemberNotNullWhenAttribute(bool returnValue, string member)
	{
		ReturnValue = returnValue;
		Members = new string[1] { member };
	}

	public _003C1781be1d_002D0c6c_002D4ed8_002Dbc91_002Dd30d80b60cb3_003EMemberNotNullWhenAttribute(bool returnValue, params string[] members)
	{
		ReturnValue = returnValue;
		Members = members;
	}
}
