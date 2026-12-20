namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property, Inherited = false, AllowMultiple = true)]
internal sealed class _003Cd33df230_002Dfba9_002D4590_002Da567_002Deec898bf2425_003EMemberNotNullAttribute : Attribute
{
	public string[] Members { get; }

	public _003Cd33df230_002Dfba9_002D4590_002Da567_002Deec898bf2425_003EMemberNotNullAttribute(string member)
	{
		Members = new string[1] { member };
	}

	public _003Cd33df230_002Dfba9_002D4590_002Da567_002Deec898bf2425_003EMemberNotNullAttribute(params string[] members)
	{
		Members = members;
	}
}
