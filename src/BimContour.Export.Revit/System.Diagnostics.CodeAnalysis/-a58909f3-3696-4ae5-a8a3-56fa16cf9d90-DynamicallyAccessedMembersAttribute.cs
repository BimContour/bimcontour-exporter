using System.Runtime.CompilerServices;

namespace System.Diagnostics.CodeAnalysis;

[_003Ca58909f3_002D3696_002D4ae5_002Da8a3_002D56fa16cf9d90_003ECompilerLoweringPreserve]
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Interface | AttributeTargets.Parameter | AttributeTargets.ReturnValue | AttributeTargets.GenericParameter, Inherited = false)]
internal sealed class _003Ca58909f3_002D3696_002D4ae5_002Da8a3_002D56fa16cf9d90_003EDynamicallyAccessedMembersAttribute : Attribute
{
	public _003Ca58909f3_002D3696_002D4ae5_002Da8a3_002D56fa16cf9d90_003EDynamicallyAccessedMemberTypes MemberTypes { get; }

	public _003Ca58909f3_002D3696_002D4ae5_002Da8a3_002D56fa16cf9d90_003EDynamicallyAccessedMembersAttribute(_003Ca58909f3_002D3696_002D4ae5_002Da8a3_002D56fa16cf9d90_003EDynamicallyAccessedMemberTypes memberTypes)
	{
		MemberTypes = memberTypes;
	}
}
