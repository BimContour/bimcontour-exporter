namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property, Inherited = false, AllowMultiple = true)]
internal sealed class _003C70427707_002D3195_002D4f3b_002Db1ea_002D97366d5a612b_003EMemberNotNullAttribute : Attribute
{
	public string[] Members { get; }

	public _003C70427707_002D3195_002D4f3b_002Db1ea_002D97366d5a612b_003EMemberNotNullAttribute(string member)
	{
		Members = new string[1] { member };
	}

	public _003C70427707_002D3195_002D4f3b_002Db1ea_002D97366d5a612b_003EMemberNotNullAttribute(params string[] members)
	{
		Members = members;
	}
}
