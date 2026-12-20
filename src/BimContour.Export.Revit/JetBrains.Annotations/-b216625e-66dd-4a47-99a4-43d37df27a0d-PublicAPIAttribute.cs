using System;
using System.Diagnostics;

namespace JetBrains.Annotations;

[_003Cb216625e_002D66dd_002D4a47_002D99a4_002D43d37df27a0d_003EMeansImplicitUse(_003Cb216625e_002D66dd_002D4a47_002D99a4_002D43d37df27a0d_003EImplicitUseTargetFlags.WithMembers)]
[AttributeUsage(AttributeTargets.All, Inherited = false)]
[Conditional("JETBRAINS_ANNOTATIONS")]
internal sealed class _003Cb216625e_002D66dd_002D4a47_002D99a4_002D43d37df27a0d_003EPublicAPIAttribute : Attribute
{
	[_003Cb216625e_002D66dd_002D4a47_002D99a4_002D43d37df27a0d_003ECanBeNull]
	public string Comment { get; }

	public _003Cb216625e_002D66dd_002D4a47_002D99a4_002D43d37df27a0d_003EPublicAPIAttribute()
	{
	}

	public _003Cb216625e_002D66dd_002D4a47_002D99a4_002D43d37df27a0d_003EPublicAPIAttribute([_003Cb216625e_002D66dd_002D4a47_002D99a4_002D43d37df27a0d_003ENotNull] string comment)
	{
		Comment = comment;
	}
}
