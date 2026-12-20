using System;
using System.Diagnostics;

namespace JetBrains.Annotations;

[AttributeUsage(AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.ReturnValue)]
[Conditional("JETBRAINS_ANNOTATIONS")]
internal sealed class _003Cb216625e_002D66dd_002D4a47_002D99a4_002D43d37df27a0d_003ECollectionAccessAttribute : Attribute
{
	public _003Cb216625e_002D66dd_002D4a47_002D99a4_002D43d37df27a0d_003ECollectionAccessType CollectionAccessType { get; }

	public _003Cb216625e_002D66dd_002D4a47_002D99a4_002D43d37df27a0d_003ECollectionAccessAttribute(_003Cb216625e_002D66dd_002D4a47_002D99a4_002D43d37df27a0d_003ECollectionAccessType collectionAccessType)
	{
		CollectionAccessType = collectionAccessType;
	}
}
