namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property, Inherited = false, AllowMultiple = true)]
internal sealed class _003C1697cecc_002D217b_002D4905_002D90e3_002De9d8fab9c9d0_003EMemberNotNullAttribute : Attribute
{
	public string[] Members { get; }

	public _003C1697cecc_002D217b_002D4905_002D90e3_002De9d8fab9c9d0_003EMemberNotNullAttribute(string member)
	{
		Members = new string[1] { member };
	}

	public _003C1697cecc_002D217b_002D4905_002D90e3_002De9d8fab9c9d0_003EMemberNotNullAttribute(params string[] members)
	{
		Members = members;
	}
}
