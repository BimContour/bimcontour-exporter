using System.ComponentModel;

namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Field, AllowMultiple = true, Inherited = false)]
internal sealed class _003C0a6e11cc_002D31a2_002D490f_002D94c1_002D0185960e7069_003EDynamicDependencyAttribute : Attribute
{
	public string MemberSignature { get; }

	public _003C0a6e11cc_002D31a2_002D490f_002D94c1_002D0185960e7069_003EDynamicallyAccessedMemberTypes MemberTypes { get; }

	public Type Type { get; }

	public string TypeName { get; }

	public string AssemblyName { get; }

	[Obsolete("This property is no longer supported.")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public string Condition { get; set; }

	public _003C0a6e11cc_002D31a2_002D490f_002D94c1_002D0185960e7069_003EDynamicDependencyAttribute(string memberSignature)
	{
		MemberSignature = memberSignature;
	}

	public _003C0a6e11cc_002D31a2_002D490f_002D94c1_002D0185960e7069_003EDynamicDependencyAttribute(string memberSignature, Type type)
	{
		MemberSignature = memberSignature;
		Type = type;
	}

	public _003C0a6e11cc_002D31a2_002D490f_002D94c1_002D0185960e7069_003EDynamicDependencyAttribute(string memberSignature, string typeName, string assemblyName)
	{
		MemberSignature = memberSignature;
		TypeName = typeName;
		AssemblyName = assemblyName;
	}

	public _003C0a6e11cc_002D31a2_002D490f_002D94c1_002D0185960e7069_003EDynamicDependencyAttribute(_003C0a6e11cc_002D31a2_002D490f_002D94c1_002D0185960e7069_003EDynamicallyAccessedMemberTypes memberTypes, Type type)
	{
		MemberTypes = memberTypes;
		Type = type;
	}

	public _003C0a6e11cc_002D31a2_002D490f_002D94c1_002D0185960e7069_003EDynamicDependencyAttribute(_003C0a6e11cc_002D31a2_002D490f_002D94c1_002D0185960e7069_003EDynamicallyAccessedMemberTypes memberTypes, string typeName, string assemblyName)
	{
		MemberTypes = memberTypes;
		TypeName = typeName;
		AssemblyName = assemblyName;
	}
}
