namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property, Inherited = false, AllowMultiple = true)]
internal sealed class _003Cd263fb95_002Dbbd1_002D4f65_002Da5b1_002D3fa6f149fde0_003EMemberNotNullAttribute : Attribute
{
	public string[] Members { get; }

	public _003Cd263fb95_002Dbbd1_002D4f65_002Da5b1_002D3fa6f149fde0_003EMemberNotNullAttribute(string member)
	{
		Members = new string[1] { member };
	}

	public _003Cd263fb95_002Dbbd1_002D4f65_002Da5b1_002D3fa6f149fde0_003EMemberNotNullAttribute(params string[] members)
	{
		Members = members;
	}
}
