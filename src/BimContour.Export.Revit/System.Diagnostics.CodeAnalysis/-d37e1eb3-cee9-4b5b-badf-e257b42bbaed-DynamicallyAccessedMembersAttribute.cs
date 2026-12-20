using System.Runtime.CompilerServices;

namespace System.Diagnostics.CodeAnalysis;

[_003Cd37e1eb3_002Dcee9_002D4b5b_002Dbadf_002De257b42bbaed_003ECompilerLoweringPreserve]
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Interface | AttributeTargets.Parameter | AttributeTargets.ReturnValue | AttributeTargets.GenericParameter, Inherited = false)]
internal sealed class _003Cd37e1eb3_002Dcee9_002D4b5b_002Dbadf_002De257b42bbaed_003EDynamicallyAccessedMembersAttribute : Attribute
{
	public _003Cd37e1eb3_002Dcee9_002D4b5b_002Dbadf_002De257b42bbaed_003EDynamicallyAccessedMemberTypes MemberTypes { get; }

	public _003Cd37e1eb3_002Dcee9_002D4b5b_002Dbadf_002De257b42bbaed_003EDynamicallyAccessedMembersAttribute(_003Cd37e1eb3_002Dcee9_002D4b5b_002Dbadf_002De257b42bbaed_003EDynamicallyAccessedMemberTypes memberTypes)
	{
		MemberTypes = memberTypes;
	}
}
