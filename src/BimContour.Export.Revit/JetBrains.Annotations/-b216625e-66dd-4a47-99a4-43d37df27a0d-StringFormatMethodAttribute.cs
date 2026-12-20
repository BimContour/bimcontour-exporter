using System;
using System.Diagnostics;

namespace JetBrains.Annotations;

[AttributeUsage(AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Delegate)]
[Conditional("JETBRAINS_ANNOTATIONS")]
internal sealed class _003Cb216625e_002D66dd_002D4a47_002D99a4_002D43d37df27a0d_003EStringFormatMethodAttribute : Attribute
{
	[_003Cb216625e_002D66dd_002D4a47_002D99a4_002D43d37df27a0d_003ENotNull]
	public string FormatParameterName { get; }

	public _003Cb216625e_002D66dd_002D4a47_002D99a4_002D43d37df27a0d_003EStringFormatMethodAttribute([_003Cb216625e_002D66dd_002D4a47_002D99a4_002D43d37df27a0d_003ENotNull] string formatParameterName)
	{
		FormatParameterName = formatParameterName;
	}
}
