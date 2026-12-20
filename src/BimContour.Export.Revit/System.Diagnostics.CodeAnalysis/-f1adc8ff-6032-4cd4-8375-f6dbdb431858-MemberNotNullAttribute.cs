namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property, Inherited = false, AllowMultiple = true)]
internal sealed class _003Cf1adc8ff_002D6032_002D4cd4_002D8375_002Df6dbdb431858_003EMemberNotNullAttribute : Attribute
{
	public string[] Members { get; }

	public _003Cf1adc8ff_002D6032_002D4cd4_002D8375_002Df6dbdb431858_003EMemberNotNullAttribute(string member)
	{
		Members = new string[1] { member };
	}

	public _003Cf1adc8ff_002D6032_002D4cd4_002D8375_002Df6dbdb431858_003EMemberNotNullAttribute(params string[] members)
	{
		Members = members;
	}
}
