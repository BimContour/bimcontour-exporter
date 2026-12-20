namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property, Inherited = false, AllowMultiple = true)]
internal sealed class _003Cad1b3b0a_002D7e56_002D4897_002Dbfef_002D3593c19cecec_003EMemberNotNullAttribute : Attribute
{
	public string[] Members { get; }

	public _003Cad1b3b0a_002D7e56_002D4897_002Dbfef_002D3593c19cecec_003EMemberNotNullAttribute(string member)
	{
		Members = new string[1] { member };
	}

	public _003Cad1b3b0a_002D7e56_002D4897_002Dbfef_002D3593c19cecec_003EMemberNotNullAttribute(params string[] members)
	{
		Members = members;
	}
}
