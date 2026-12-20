using System.Runtime.CompilerServices;

namespace System.Diagnostics.CodeAnalysis;

[_003C1781be1d_002D0c6c_002D4ed8_002Dbc91_002Dd30d80b60cb3_003ECompilerLoweringPreserve]
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Interface | AttributeTargets.Parameter | AttributeTargets.ReturnValue | AttributeTargets.GenericParameter, Inherited = false)]
internal sealed class _003C1781be1d_002D0c6c_002D4ed8_002Dbc91_002Dd30d80b60cb3_003EDynamicallyAccessedMembersAttribute : Attribute
{
	public _003C1781be1d_002D0c6c_002D4ed8_002Dbc91_002Dd30d80b60cb3_003EDynamicallyAccessedMemberTypes MemberTypes { get; }

	public _003C1781be1d_002D0c6c_002D4ed8_002Dbc91_002Dd30d80b60cb3_003EDynamicallyAccessedMembersAttribute(_003C1781be1d_002D0c6c_002D4ed8_002Dbc91_002Dd30d80b60cb3_003EDynamicallyAccessedMemberTypes memberTypes)
	{
		MemberTypes = memberTypes;
	}
}
