namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property, Inherited = false, AllowMultiple = true)]
internal sealed class _003Cb1f94a1c_002D6e99_002D4871_002D9dde_002D2264a4bfe89c_003EMemberNotNullAttribute : Attribute
{
	public string[] Members { get; }

	public _003Cb1f94a1c_002D6e99_002D4871_002D9dde_002D2264a4bfe89c_003EMemberNotNullAttribute(string member)
	{
		Members = new string[1] { member };
	}

	public _003Cb1f94a1c_002D6e99_002D4871_002D9dde_002D2264a4bfe89c_003EMemberNotNullAttribute(params string[] members)
	{
		Members = members;
	}
}
