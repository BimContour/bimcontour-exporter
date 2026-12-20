namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property, Inherited = false, AllowMultiple = true)]
internal sealed class _003C827fbed1_002Def98_002D4bbe_002D9fdd_002Daec5b94fa338_003EMemberNotNullAttribute : Attribute
{
	public string[] Members { get; }

	public _003C827fbed1_002Def98_002D4bbe_002D9fdd_002Daec5b94fa338_003EMemberNotNullAttribute(string member)
	{
		Members = new string[1] { member };
	}

	public _003C827fbed1_002Def98_002D4bbe_002D9fdd_002Daec5b94fa338_003EMemberNotNullAttribute(params string[] members)
	{
		Members = members;
	}
}
