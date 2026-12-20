namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property, Inherited = false, AllowMultiple = true)]
internal sealed class _003C8e812d1d_002Df6ce_002D4119_002Db55c_002D122aec97241b_003EMemberNotNullAttribute : Attribute
{
	public string[] Members { get; }

	public _003C8e812d1d_002Df6ce_002D4119_002Db55c_002D122aec97241b_003EMemberNotNullAttribute(string member)
	{
		Members = new string[1] { member };
	}

	public _003C8e812d1d_002Df6ce_002D4119_002Db55c_002D122aec97241b_003EMemberNotNullAttribute(params string[] members)
	{
		Members = members;
	}
}
