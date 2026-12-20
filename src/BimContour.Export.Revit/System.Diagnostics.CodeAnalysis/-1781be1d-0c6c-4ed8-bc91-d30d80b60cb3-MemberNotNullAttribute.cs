namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property, Inherited = false, AllowMultiple = true)]
internal sealed class _003C1781be1d_002D0c6c_002D4ed8_002Dbc91_002Dd30d80b60cb3_003EMemberNotNullAttribute : Attribute
{
	public string[] Members { get; }

	public _003C1781be1d_002D0c6c_002D4ed8_002Dbc91_002Dd30d80b60cb3_003EMemberNotNullAttribute(string member)
	{
		Members = new string[1] { member };
	}

	public _003C1781be1d_002D0c6c_002D4ed8_002Dbc91_002Dd30d80b60cb3_003EMemberNotNullAttribute(params string[] members)
	{
		Members = members;
	}
}
