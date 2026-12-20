namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property, Inherited = false, AllowMultiple = true)]
internal sealed class _003C8d1b3afd_002D3739_002D4764_002Da95a_002Dbbad9fb63b8d_003EMemberNotNullAttribute : Attribute
{
	public string[] Members { get; }

	public _003C8d1b3afd_002D3739_002D4764_002Da95a_002Dbbad9fb63b8d_003EMemberNotNullAttribute(string member)
	{
		Members = new string[1] { member };
	}

	public _003C8d1b3afd_002D3739_002D4764_002Da95a_002Dbbad9fb63b8d_003EMemberNotNullAttribute(params string[] members)
	{
		Members = members;
	}
}
