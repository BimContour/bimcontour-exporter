namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property, Inherited = false, AllowMultiple = true)]
internal sealed class _003Cbcf44cab_002D4ef0_002D4720_002Dbb0d_002D459ee7394271_003EMemberNotNullAttribute : Attribute
{
	public string[] Members { get; }

	public _003Cbcf44cab_002D4ef0_002D4720_002Dbb0d_002D459ee7394271_003EMemberNotNullAttribute(string member)
	{
		Members = new string[1] { member };
	}

	public _003Cbcf44cab_002D4ef0_002D4720_002Dbb0d_002D459ee7394271_003EMemberNotNullAttribute(params string[] members)
	{
		Members = members;
	}
}
