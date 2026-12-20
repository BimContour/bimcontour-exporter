namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property, Inherited = false, AllowMultiple = true)]
internal sealed class _003C0a6e11cc_002D31a2_002D490f_002D94c1_002D0185960e7069_003EMemberNotNullAttribute : Attribute
{
	public string[] Members { get; }

	public _003C0a6e11cc_002D31a2_002D490f_002D94c1_002D0185960e7069_003EMemberNotNullAttribute(string member)
	{
		Members = new string[1] { member };
	}

	public _003C0a6e11cc_002D31a2_002D490f_002D94c1_002D0185960e7069_003EMemberNotNullAttribute(params string[] members)
	{
		Members = members;
	}
}
