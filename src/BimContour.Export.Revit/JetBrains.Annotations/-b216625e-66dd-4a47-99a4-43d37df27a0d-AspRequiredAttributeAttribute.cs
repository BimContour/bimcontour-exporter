using System;
using System.Diagnostics;

namespace JetBrains.Annotations;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
[Conditional("JETBRAINS_ANNOTATIONS")]
internal sealed class _003Cb216625e_002D66dd_002D4a47_002D99a4_002D43d37df27a0d_003EAspRequiredAttributeAttribute : Attribute
{
	[_003Cb216625e_002D66dd_002D4a47_002D99a4_002D43d37df27a0d_003ENotNull]
	public string Attribute { get; }

	public _003Cb216625e_002D66dd_002D4a47_002D99a4_002D43d37df27a0d_003EAspRequiredAttributeAttribute([_003Cb216625e_002D66dd_002D4a47_002D99a4_002D43d37df27a0d_003ENotNull] string attribute)
	{
		Attribute = attribute;
	}
}
