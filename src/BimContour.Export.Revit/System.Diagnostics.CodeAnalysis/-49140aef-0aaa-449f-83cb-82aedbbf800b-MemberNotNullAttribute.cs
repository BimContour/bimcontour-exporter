namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property, Inherited = false, AllowMultiple = true)]
internal sealed class _003C49140aef_002D0aaa_002D449f_002D83cb_002D82aedbbf800b_003EMemberNotNullAttribute : Attribute
{
	public string[] Members { get; }

	public _003C49140aef_002D0aaa_002D449f_002D83cb_002D82aedbbf800b_003EMemberNotNullAttribute(string member)
	{
		Members = new string[1] { member };
	}

	public _003C49140aef_002D0aaa_002D449f_002D83cb_002D82aedbbf800b_003EMemberNotNullAttribute(params string[] members)
	{
		Members = members;
	}
}
