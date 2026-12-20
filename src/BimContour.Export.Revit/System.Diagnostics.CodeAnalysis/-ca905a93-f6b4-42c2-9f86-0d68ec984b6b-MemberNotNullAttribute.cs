namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property, Inherited = false, AllowMultiple = true)]
internal sealed class _003Cca905a93_002Df6b4_002D42c2_002D9f86_002D0d68ec984b6b_003EMemberNotNullAttribute : Attribute
{
	public string[] Members { get; }

	public _003Cca905a93_002Df6b4_002D42c2_002D9f86_002D0d68ec984b6b_003EMemberNotNullAttribute(string member)
	{
		Members = new string[1] { member };
	}

	public _003Cca905a93_002Df6b4_002D42c2_002D9f86_002D0d68ec984b6b_003EMemberNotNullAttribute(params string[] members)
	{
		Members = members;
	}
}
