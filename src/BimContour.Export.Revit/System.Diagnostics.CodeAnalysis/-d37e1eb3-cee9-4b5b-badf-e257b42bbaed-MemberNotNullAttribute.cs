namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property, Inherited = false, AllowMultiple = true)]
internal sealed class _003Cd37e1eb3_002Dcee9_002D4b5b_002Dbadf_002De257b42bbaed_003EMemberNotNullAttribute : Attribute
{
	public string[] Members { get; }

	public _003Cd37e1eb3_002Dcee9_002D4b5b_002Dbadf_002De257b42bbaed_003EMemberNotNullAttribute(string member)
	{
		Members = new string[1] { member };
	}

	public _003Cd37e1eb3_002Dcee9_002D4b5b_002Dbadf_002De257b42bbaed_003EMemberNotNullAttribute(params string[] members)
	{
		Members = members;
	}
}
