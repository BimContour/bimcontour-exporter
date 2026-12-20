namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property, Inherited = false, AllowMultiple = true)]
internal sealed class _003C84867523_002D4b3d_002D402b_002D8cb4_002Dae66d1ed8bd4_003EMemberNotNullAttribute : Attribute
{
	public string[] Members { get; }

	public _003C84867523_002D4b3d_002D402b_002D8cb4_002Dae66d1ed8bd4_003EMemberNotNullAttribute(string member)
	{
		Members = new string[1] { member };
	}

	public _003C84867523_002D4b3d_002D402b_002D8cb4_002Dae66d1ed8bd4_003EMemberNotNullAttribute(params string[] members)
	{
		Members = members;
	}
}
