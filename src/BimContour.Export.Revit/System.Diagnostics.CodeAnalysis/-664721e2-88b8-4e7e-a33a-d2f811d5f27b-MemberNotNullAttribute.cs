namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property, Inherited = false, AllowMultiple = true)]
internal sealed class _003C664721e2_002D88b8_002D4e7e_002Da33a_002Dd2f811d5f27b_003EMemberNotNullAttribute : Attribute
{
	public string[] Members { get; }

	public _003C664721e2_002D88b8_002D4e7e_002Da33a_002Dd2f811d5f27b_003EMemberNotNullAttribute(string member)
	{
		Members = new string[1] { member };
	}

	public _003C664721e2_002D88b8_002D4e7e_002Da33a_002Dd2f811d5f27b_003EMemberNotNullAttribute(params string[] members)
	{
		Members = members;
	}
}
