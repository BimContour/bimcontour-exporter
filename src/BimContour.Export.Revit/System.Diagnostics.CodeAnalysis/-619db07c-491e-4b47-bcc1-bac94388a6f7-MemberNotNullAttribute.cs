namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property, Inherited = false, AllowMultiple = true)]
internal sealed class _003C619db07c_002D491e_002D4b47_002Dbcc1_002Dbac94388a6f7_003EMemberNotNullAttribute : Attribute
{
	public string[] Members { get; }

	public _003C619db07c_002D491e_002D4b47_002Dbcc1_002Dbac94388a6f7_003EMemberNotNullAttribute(string member)
	{
		Members = new string[1] { member };
	}

	public _003C619db07c_002D491e_002D4b47_002Dbcc1_002Dbac94388a6f7_003EMemberNotNullAttribute(params string[] members)
	{
		Members = members;
	}
}
