namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property, Inherited = false, AllowMultiple = true)]
internal sealed class _003Cbe2efced_002Dc1f0_002D43ad_002Dae8e_002Dc13e1e8d2a9a_003EMemberNotNullAttribute : Attribute
{
	public string[] Members { get; }

	public _003Cbe2efced_002Dc1f0_002D43ad_002Dae8e_002Dc13e1e8d2a9a_003EMemberNotNullAttribute(string member)
	{
		Members = new string[1] { member };
	}

	public _003Cbe2efced_002Dc1f0_002D43ad_002Dae8e_002Dc13e1e8d2a9a_003EMemberNotNullAttribute(params string[] members)
	{
		Members = members;
	}
}
