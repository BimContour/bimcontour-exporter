namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property, Inherited = false, AllowMultiple = true)]
[ExcludeFromCodeCoverage]
internal sealed class _003Cf7ebd069_002D2166_002D4a7c_002Da842_002D38698e076303_003EMemberNotNullAttribute : Attribute
{
	public string[] Members { get; }

	public _003Cf7ebd069_002D2166_002D4a7c_002Da842_002D38698e076303_003EMemberNotNullAttribute(string member)
	{
		Members = new string[1] { member };
	}

	public _003Cf7ebd069_002D2166_002D4a7c_002Da842_002D38698e076303_003EMemberNotNullAttribute(params string[] members)
	{
		Members = members;
	}
}
