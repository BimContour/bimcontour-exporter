using System.Runtime.CompilerServices;

namespace System.Diagnostics.CodeAnalysis;

[_003Ce74032c8_002D0baa_002D4678_002D9960_002D75806a80a654_003ECompilerLoweringPreserve]
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Interface | AttributeTargets.Parameter | AttributeTargets.ReturnValue | AttributeTargets.GenericParameter, Inherited = false)]
internal sealed class _003Ce74032c8_002D0baa_002D4678_002D9960_002D75806a80a654_003EDynamicallyAccessedMembersAttribute : Attribute
{
	public _003Ce74032c8_002D0baa_002D4678_002D9960_002D75806a80a654_003EDynamicallyAccessedMemberTypes MemberTypes { get; }

	public _003Ce74032c8_002D0baa_002D4678_002D9960_002D75806a80a654_003EDynamicallyAccessedMembersAttribute(_003Ce74032c8_002D0baa_002D4678_002D9960_002D75806a80a654_003EDynamicallyAccessedMemberTypes memberTypes)
	{
		MemberTypes = memberTypes;
	}
}
