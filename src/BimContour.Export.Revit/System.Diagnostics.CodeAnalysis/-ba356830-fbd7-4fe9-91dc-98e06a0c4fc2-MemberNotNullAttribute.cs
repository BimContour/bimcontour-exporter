namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property, Inherited = false, AllowMultiple = true)]
internal sealed class _003Cba356830_002Dfbd7_002D4fe9_002D91dc_002D98e06a0c4fc2_003EMemberNotNullAttribute : Attribute
{
	public string[] Members { get; }

	public _003Cba356830_002Dfbd7_002D4fe9_002D91dc_002D98e06a0c4fc2_003EMemberNotNullAttribute(string member)
	{
		Members = new string[1] { member };
	}

	public _003Cba356830_002Dfbd7_002D4fe9_002D91dc_002D98e06a0c4fc2_003EMemberNotNullAttribute(params string[] members)
	{
		Members = members;
	}
}
