namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property, Inherited = false, AllowMultiple = true)]
internal sealed class _003Ce4cd5fa3_002D43dd_002D44ac_002Daef9_002D958863ad3236_003EMemberNotNullAttribute : Attribute
{
	public string[] Members { get; }

	public _003Ce4cd5fa3_002D43dd_002D44ac_002Daef9_002D958863ad3236_003EMemberNotNullAttribute(string member)
	{
		Members = new string[1] { member };
	}

	public _003Ce4cd5fa3_002D43dd_002D44ac_002Daef9_002D958863ad3236_003EMemberNotNullAttribute(params string[] members)
	{
		Members = members;
	}
}
