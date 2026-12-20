namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property, Inherited = false, AllowMultiple = true)]
internal sealed class _003Cf4f5f2aa_002Dfdc0_002D4274_002D94a7_002Def43d0100ed5_003EMemberNotNullAttribute : Attribute
{
	public string[] Members { get; }

	public _003Cf4f5f2aa_002Dfdc0_002D4274_002D94a7_002Def43d0100ed5_003EMemberNotNullAttribute(string member)
	{
		Members = new string[1] { member };
	}

	public _003Cf4f5f2aa_002Dfdc0_002D4274_002D94a7_002Def43d0100ed5_003EMemberNotNullAttribute(params string[] members)
	{
		Members = members;
	}
}
