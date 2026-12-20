namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property, Inherited = false, AllowMultiple = true)]
internal sealed class _003C69efc8fa_002D124d_002D4314_002Db6ae_002De6c1d4dba345_003EMemberNotNullAttribute : Attribute
{
	public string[] Members { get; }

	public _003C69efc8fa_002D124d_002D4314_002Db6ae_002De6c1d4dba345_003EMemberNotNullAttribute(string member)
	{
		Members = new string[1] { member };
	}

	public _003C69efc8fa_002D124d_002D4314_002Db6ae_002De6c1d4dba345_003EMemberNotNullAttribute(params string[] members)
	{
		Members = members;
	}
}
