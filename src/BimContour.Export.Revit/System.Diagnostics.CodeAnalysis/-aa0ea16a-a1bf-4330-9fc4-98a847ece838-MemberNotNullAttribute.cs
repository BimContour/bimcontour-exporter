namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property, Inherited = false, AllowMultiple = true)]
internal sealed class _003Caa0ea16a_002Da1bf_002D4330_002D9fc4_002D98a847ece838_003EMemberNotNullAttribute : Attribute
{
	public string[] Members { get; }

	public _003Caa0ea16a_002Da1bf_002D4330_002D9fc4_002D98a847ece838_003EMemberNotNullAttribute(string member)
	{
		Members = new string[1] { member };
	}

	public _003Caa0ea16a_002Da1bf_002D4330_002D9fc4_002D98a847ece838_003EMemberNotNullAttribute(params string[] members)
	{
		Members = members;
	}
}
