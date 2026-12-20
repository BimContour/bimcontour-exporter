namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property, Inherited = false, AllowMultiple = true)]
internal sealed class _003Cdd4feb1a_002Dce47_002D44b0_002Da55e_002D354f612d07a1_003EMemberNotNullAttribute : Attribute
{
	public string[] Members { get; }

	public _003Cdd4feb1a_002Dce47_002D44b0_002Da55e_002D354f612d07a1_003EMemberNotNullAttribute(string member)
	{
		Members = new string[1] { member };
	}

	public _003Cdd4feb1a_002Dce47_002D44b0_002Da55e_002D354f612d07a1_003EMemberNotNullAttribute(params string[] members)
	{
		Members = members;
	}
}
