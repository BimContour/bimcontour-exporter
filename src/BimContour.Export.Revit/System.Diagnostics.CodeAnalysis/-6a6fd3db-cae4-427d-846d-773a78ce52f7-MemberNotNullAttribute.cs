namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property, Inherited = false, AllowMultiple = true)]
internal sealed class _003C6a6fd3db_002Dcae4_002D427d_002D846d_002D773a78ce52f7_003EMemberNotNullAttribute : Attribute
{
	public string[] Members { get; }

	public _003C6a6fd3db_002Dcae4_002D427d_002D846d_002D773a78ce52f7_003EMemberNotNullAttribute(string member)
	{
		Members = new string[1] { member };
	}

	public _003C6a6fd3db_002Dcae4_002D427d_002D846d_002D773a78ce52f7_003EMemberNotNullAttribute(params string[] members)
	{
		Members = members;
	}
}
