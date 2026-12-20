using System.Runtime.CompilerServices;

namespace System.Diagnostics.CodeAnalysis;

[_003C0a6e11cc_002D31a2_002D490f_002D94c1_002D0185960e7069_003ECompilerLoweringPreserve]
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Interface | AttributeTargets.Parameter | AttributeTargets.ReturnValue | AttributeTargets.GenericParameter, Inherited = false)]
internal sealed class _003C0a6e11cc_002D31a2_002D490f_002D94c1_002D0185960e7069_003EDynamicallyAccessedMembersAttribute : Attribute
{
	public _003C0a6e11cc_002D31a2_002D490f_002D94c1_002D0185960e7069_003EDynamicallyAccessedMemberTypes MemberTypes { get; }

	public _003C0a6e11cc_002D31a2_002D490f_002D94c1_002D0185960e7069_003EDynamicallyAccessedMembersAttribute(_003C0a6e11cc_002D31a2_002D490f_002D94c1_002D0185960e7069_003EDynamicallyAccessedMemberTypes memberTypes)
	{
		MemberTypes = memberTypes;
	}
}
