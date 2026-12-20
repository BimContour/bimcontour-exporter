namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property, Inherited = false, AllowMultiple = true)]
internal sealed class _003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EMemberNotNullAttribute : Attribute
{
	public string[] Members { get; }

	public _003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EMemberNotNullAttribute(string member)
	{
		Members = new string[1] { member };
	}

	public _003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EMemberNotNullAttribute(params string[] members)
	{
		Members = members;
	}
}
