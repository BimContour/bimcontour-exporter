using System.Runtime.CompilerServices;

namespace System.Diagnostics.CodeAnalysis;

[_003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003ECompilerLoweringPreserve]
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Interface | AttributeTargets.Parameter | AttributeTargets.ReturnValue | AttributeTargets.GenericParameter, Inherited = false)]
internal sealed class _003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003EDynamicallyAccessedMembersAttribute : Attribute
{
	public _003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003EDynamicallyAccessedMemberTypes MemberTypes { get; }

	public _003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003EDynamicallyAccessedMembersAttribute(_003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003EDynamicallyAccessedMemberTypes memberTypes)
	{
		MemberTypes = memberTypes;
	}
}
