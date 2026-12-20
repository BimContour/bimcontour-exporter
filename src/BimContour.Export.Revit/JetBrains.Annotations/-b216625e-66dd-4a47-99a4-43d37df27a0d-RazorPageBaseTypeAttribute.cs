using System;
using System.Diagnostics;

namespace JetBrains.Annotations;

[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
[Conditional("JETBRAINS_ANNOTATIONS")]
internal sealed class _003Cb216625e_002D66dd_002D4a47_002D99a4_002D43d37df27a0d_003ERazorPageBaseTypeAttribute : Attribute
{
	[_003Cb216625e_002D66dd_002D4a47_002D99a4_002D43d37df27a0d_003ENotNull]
	public string BaseType { get; }

	[_003Cb216625e_002D66dd_002D4a47_002D99a4_002D43d37df27a0d_003ECanBeNull]
	public string PageName { get; }

	public _003Cb216625e_002D66dd_002D4a47_002D99a4_002D43d37df27a0d_003ERazorPageBaseTypeAttribute([_003Cb216625e_002D66dd_002D4a47_002D99a4_002D43d37df27a0d_003ENotNull] string baseType)
	{
		BaseType = baseType;
	}

	public _003Cb216625e_002D66dd_002D4a47_002D99a4_002D43d37df27a0d_003ERazorPageBaseTypeAttribute([_003Cb216625e_002D66dd_002D4a47_002D99a4_002D43d37df27a0d_003ENotNull] string baseType, string pageName)
	{
		BaseType = baseType;
		PageName = pageName;
	}
}
