namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property, Inherited = false, AllowMultiple = true)]
internal sealed class _003C73433066_002Dae67_002D49d4_002D8c34_002D2c59a8fccd29_003EMemberNotNullAttribute : Attribute
{
	public string[] Members { get; }

	public _003C73433066_002Dae67_002D49d4_002D8c34_002D2c59a8fccd29_003EMemberNotNullAttribute(string member)
	{
		Members = new string[1] { member };
	}

	public _003C73433066_002Dae67_002D49d4_002D8c34_002D2c59a8fccd29_003EMemberNotNullAttribute(params string[] members)
	{
		Members = members;
	}
}
