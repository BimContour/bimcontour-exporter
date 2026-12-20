namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property, Inherited = false, AllowMultiple = true)]
internal sealed class _003Cdb4730a4_002D3c9c_002D409e_002D92ac_002Db48c07ded52a_003EMemberNotNullAttribute : Attribute
{
	public string[] Members { get; }

	public _003Cdb4730a4_002D3c9c_002D409e_002D92ac_002Db48c07ded52a_003EMemberNotNullAttribute(string member)
	{
		Members = new string[1] { member };
	}

	public _003Cdb4730a4_002D3c9c_002D409e_002D92ac_002Db48c07ded52a_003EMemberNotNullAttribute(params string[] members)
	{
		Members = members;
	}
}
