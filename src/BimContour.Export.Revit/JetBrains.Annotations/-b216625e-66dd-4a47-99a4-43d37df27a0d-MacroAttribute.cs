using System;
using System.Diagnostics;

namespace JetBrains.Annotations;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Parameter, AllowMultiple = true)]
[Conditional("JETBRAINS_ANNOTATIONS")]
internal sealed class _003Cb216625e_002D66dd_002D4a47_002D99a4_002D43d37df27a0d_003EMacroAttribute : Attribute
{
	[_003Cb216625e_002D66dd_002D4a47_002D99a4_002D43d37df27a0d_003ECanBeNull]
	public string Expression { get; set; }

	public int Editable { get; set; }

	[_003Cb216625e_002D66dd_002D4a47_002D99a4_002D43d37df27a0d_003ECanBeNull]
	public string Target { get; set; }
}
