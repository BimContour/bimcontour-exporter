using System;
using System.Diagnostics;

namespace JetBrains.Annotations;

[AttributeUsage(AttributeTargets.Parameter)]
[Conditional("JETBRAINS_ANNOTATIONS")]
internal sealed class _003Cb216625e_002D66dd_002D4a47_002D99a4_002D43d37df27a0d_003EAssertionConditionAttribute : Attribute
{
	public _003Cb216625e_002D66dd_002D4a47_002D99a4_002D43d37df27a0d_003EAssertionConditionType ConditionType { get; }

	public _003Cb216625e_002D66dd_002D4a47_002D99a4_002D43d37df27a0d_003EAssertionConditionAttribute(_003Cb216625e_002D66dd_002D4a47_002D99a4_002D43d37df27a0d_003EAssertionConditionType conditionType)
	{
		ConditionType = conditionType;
	}
}
