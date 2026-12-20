namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property, Inherited = false, AllowMultiple = true)]
internal sealed class _003Ca58909f3_002D3696_002D4ae5_002Da8a3_002D56fa16cf9d90_003EMemberNotNullAttribute : Attribute
{
	public string[] Members { get; }

	public _003Ca58909f3_002D3696_002D4ae5_002Da8a3_002D56fa16cf9d90_003EMemberNotNullAttribute(string member)
	{
		Members = new string[1] { member };
	}

	public _003Ca58909f3_002D3696_002D4ae5_002Da8a3_002D56fa16cf9d90_003EMemberNotNullAttribute(params string[] members)
	{
		Members = members;
	}
}
