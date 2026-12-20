namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property, Inherited = false, AllowMultiple = true)]
internal sealed class _003C1ac23baa_002D269b_002D45c9_002Dafeb_002D23fbb2dd0f50_003EMemberNotNullAttribute : Attribute
{
	public string[] Members { get; }

	public _003C1ac23baa_002D269b_002D45c9_002Dafeb_002D23fbb2dd0f50_003EMemberNotNullAttribute(string member)
	{
		Members = new string[1] { member };
	}

	public _003C1ac23baa_002D269b_002D45c9_002Dafeb_002D23fbb2dd0f50_003EMemberNotNullAttribute(params string[] members)
	{
		Members = members;
	}
}
