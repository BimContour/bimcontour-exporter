namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property, Inherited = false, AllowMultiple = true)]
internal sealed class _003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003EMemberNotNullAttribute : Attribute
{
	public string[] Members { get; }

	public _003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003EMemberNotNullAttribute(string member)
	{
		Members = new string[1] { member };
	}

	public _003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003EMemberNotNullAttribute(params string[] members)
	{
		Members = members;
	}
}
