namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property, Inherited = false, AllowMultiple = true)]
internal sealed class _003Ce74032c8_002D0baa_002D4678_002D9960_002D75806a80a654_003EMemberNotNullAttribute : Attribute
{
	public string[] Members { get; }

	public _003Ce74032c8_002D0baa_002D4678_002D9960_002D75806a80a654_003EMemberNotNullAttribute(string member)
	{
		Members = new string[1] { member };
	}

	public _003Ce74032c8_002D0baa_002D4678_002D9960_002D75806a80a654_003EMemberNotNullAttribute(params string[] members)
	{
		Members = members;
	}
}
