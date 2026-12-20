namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property, Inherited = false, AllowMultiple = true)]
internal sealed class _003C17786404_002D3799_002D472f_002D9662_002D96219f3ed82b_003EMemberNotNullAttribute : Attribute
{
	public string[] Members { get; }

	public _003C17786404_002D3799_002D472f_002D9662_002D96219f3ed82b_003EMemberNotNullAttribute(string member)
	{
		Members = new string[1] { member };
	}

	public _003C17786404_002D3799_002D472f_002D9662_002D96219f3ed82b_003EMemberNotNullAttribute(params string[] members)
	{
		Members = members;
	}
}
