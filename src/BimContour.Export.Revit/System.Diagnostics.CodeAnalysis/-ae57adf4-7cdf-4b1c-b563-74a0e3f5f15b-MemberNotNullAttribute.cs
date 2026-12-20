namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property, Inherited = false, AllowMultiple = true)]
internal sealed class _003Cae57adf4_002D7cdf_002D4b1c_002Db563_002D74a0e3f5f15b_003EMemberNotNullAttribute : Attribute
{
	public string[] Members { get; }

	public _003Cae57adf4_002D7cdf_002D4b1c_002Db563_002D74a0e3f5f15b_003EMemberNotNullAttribute(string member)
	{
		Members = new string[1] { member };
	}

	public _003Cae57adf4_002D7cdf_002D4b1c_002Db563_002D74a0e3f5f15b_003EMemberNotNullAttribute(params string[] members)
	{
		Members = members;
	}
}
