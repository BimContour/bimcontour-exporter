namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property, Inherited = false, AllowMultiple = true)]
internal sealed class _003Cb31907d0_002D9be7_002D4d10_002Db6a3_002D6eeb22f33a85_003EMemberNotNullWhenAttribute : Attribute
{
	public bool ReturnValue { get; }

	public string[] Members { get; }

	public _003Cb31907d0_002D9be7_002D4d10_002Db6a3_002D6eeb22f33a85_003EMemberNotNullWhenAttribute(bool returnValue, string member)
	{
		ReturnValue = returnValue;
		Members = new string[1] { member };
	}

	public _003Cb31907d0_002D9be7_002D4d10_002Db6a3_002D6eeb22f33a85_003EMemberNotNullWhenAttribute(bool returnValue, params string[] members)
	{
		ReturnValue = returnValue;
		Members = members;
	}
}
