namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property, Inherited = false, AllowMultiple = true)]
internal sealed class _003C9b4d879f_002Db961_002D4513_002Db276_002D2ce224b47007_003EMemberNotNullAttribute : Attribute
{
	public string[] Members { get; }

	public _003C9b4d879f_002Db961_002D4513_002Db276_002D2ce224b47007_003EMemberNotNullAttribute(string member)
	{
		Members = new string[1] { member };
	}

	public _003C9b4d879f_002Db961_002D4513_002Db276_002D2ce224b47007_003EMemberNotNullAttribute(params string[] members)
	{
		Members = members;
	}
}
