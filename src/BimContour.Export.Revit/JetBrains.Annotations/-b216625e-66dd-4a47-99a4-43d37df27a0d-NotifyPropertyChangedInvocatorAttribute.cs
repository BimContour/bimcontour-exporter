using System;
using System.Diagnostics;

namespace JetBrains.Annotations;

[AttributeUsage(AttributeTargets.Method)]
[Conditional("JETBRAINS_ANNOTATIONS")]
internal sealed class _003Cb216625e_002D66dd_002D4a47_002D99a4_002D43d37df27a0d_003ENotifyPropertyChangedInvocatorAttribute : Attribute
{
	[_003Cb216625e_002D66dd_002D4a47_002D99a4_002D43d37df27a0d_003ECanBeNull]
	public string ParameterName { get; }

	public _003Cb216625e_002D66dd_002D4a47_002D99a4_002D43d37df27a0d_003ENotifyPropertyChangedInvocatorAttribute()
	{
	}

	public _003Cb216625e_002D66dd_002D4a47_002D99a4_002D43d37df27a0d_003ENotifyPropertyChangedInvocatorAttribute([_003Cb216625e_002D66dd_002D4a47_002D99a4_002D43d37df27a0d_003ENotNull] string parameterName)
	{
		ParameterName = parameterName;
	}
}
