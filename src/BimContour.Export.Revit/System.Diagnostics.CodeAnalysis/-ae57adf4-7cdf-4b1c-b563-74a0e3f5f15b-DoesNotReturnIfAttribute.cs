namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Parameter, Inherited = false)]
internal sealed class _003Cae57adf4_002D7cdf_002D4b1c_002Db563_002D74a0e3f5f15b_003EDoesNotReturnIfAttribute : Attribute
{
	public bool ParameterValue { get; }

	public _003Cae57adf4_002D7cdf_002D4b1c_002Db563_002D74a0e3f5f15b_003EDoesNotReturnIfAttribute(bool parameterValue)
	{
		ParameterValue = parameterValue;
	}
}
