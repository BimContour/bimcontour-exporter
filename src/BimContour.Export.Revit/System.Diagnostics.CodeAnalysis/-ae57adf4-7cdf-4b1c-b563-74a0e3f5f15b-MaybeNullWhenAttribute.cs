namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Parameter, Inherited = false)]
internal sealed class _003Cae57adf4_002D7cdf_002D4b1c_002Db563_002D74a0e3f5f15b_003EMaybeNullWhenAttribute : Attribute
{
	public bool ReturnValue { get; }

	public _003Cae57adf4_002D7cdf_002D4b1c_002Db563_002D74a0e3f5f15b_003EMaybeNullWhenAttribute(bool returnValue)
	{
		ReturnValue = returnValue;
	}
}
