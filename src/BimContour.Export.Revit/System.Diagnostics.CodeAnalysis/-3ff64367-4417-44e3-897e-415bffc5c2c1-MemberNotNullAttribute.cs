namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property, Inherited = false, AllowMultiple = true)]
internal sealed class _003C3ff64367_002D4417_002D44e3_002D897e_002D415bffc5c2c1_003EMemberNotNullAttribute : Attribute
{
	public string[] Members { get; }

	public _003C3ff64367_002D4417_002D44e3_002D897e_002D415bffc5c2c1_003EMemberNotNullAttribute(string member)
	{
		Members = new string[1] { member };
	}

	public _003C3ff64367_002D4417_002D44e3_002D897e_002D415bffc5c2c1_003EMemberNotNullAttribute(params string[] members)
	{
		Members = members;
	}
}
