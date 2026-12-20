namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property, Inherited = false, AllowMultiple = true)]
internal sealed class _003C6b84e14c_002De187_002D4da2_002D8f3a_002D954008d2d709_003EMemberNotNullAttribute : Attribute
{
	public string[] Members { get; }

	public _003C6b84e14c_002De187_002D4da2_002D8f3a_002D954008d2d709_003EMemberNotNullAttribute(string member)
	{
		Members = new string[1] { member };
	}

	public _003C6b84e14c_002De187_002D4da2_002D8f3a_002D954008d2d709_003EMemberNotNullAttribute(params string[] members)
	{
		Members = members;
	}
}
