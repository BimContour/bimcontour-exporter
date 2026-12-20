using System;
using System.Diagnostics;

namespace JetBrains.Annotations;

[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = true)]
[Conditional("JETBRAINS_ANNOTATIONS")]
internal sealed class _003Cb216625e_002D66dd_002D4a47_002D99a4_002D43d37df27a0d_003EAspMvcAreaPartialViewLocationFormatAttribute : Attribute
{
	[_003Cb216625e_002D66dd_002D4a47_002D99a4_002D43d37df27a0d_003ENotNull]
	public string Format { get; }

	public _003Cb216625e_002D66dd_002D4a47_002D99a4_002D43d37df27a0d_003EAspMvcAreaPartialViewLocationFormatAttribute([_003Cb216625e_002D66dd_002D4a47_002D99a4_002D43d37df27a0d_003ENotNull] string format)
	{
		Format = format;
	}
}
