namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property, Inherited = false, AllowMultiple = true)]
internal sealed class _003C1b7eb204_002Dfc3f_002D462b_002D9eb5_002D2e2fc79e2cfe_003EMemberNotNullAttribute : Attribute
{
	public string[] Members { get; }

	public _003C1b7eb204_002Dfc3f_002D462b_002D9eb5_002D2e2fc79e2cfe_003EMemberNotNullAttribute(string member)
	{
		Members = new string[1] { member };
	}

	public _003C1b7eb204_002Dfc3f_002D462b_002D9eb5_002D2e2fc79e2cfe_003EMemberNotNullAttribute(params string[] members)
	{
		Members = members;
	}
}
