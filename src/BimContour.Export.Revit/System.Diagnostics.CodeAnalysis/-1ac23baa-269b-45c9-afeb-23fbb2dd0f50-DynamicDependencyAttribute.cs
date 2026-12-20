namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Field, AllowMultiple = true, Inherited = false)]
internal sealed class _003C1ac23baa_002D269b_002D45c9_002Dafeb_002D23fbb2dd0f50_003EDynamicDependencyAttribute : Attribute
{
	public string? MemberSignature { get; }

	public _003C1ac23baa_002D269b_002D45c9_002Dafeb_002D23fbb2dd0f50_003EDynamicallyAccessedMemberTypes MemberTypes { get; }

	public Type? Type { get; }

	public string? TypeName { get; }

	public string? AssemblyName { get; }

	public string? Condition { get; set; }

	public _003C1ac23baa_002D269b_002D45c9_002Dafeb_002D23fbb2dd0f50_003EDynamicDependencyAttribute(string memberSignature)
	{
		MemberSignature = memberSignature;
	}

	public _003C1ac23baa_002D269b_002D45c9_002Dafeb_002D23fbb2dd0f50_003EDynamicDependencyAttribute(string memberSignature, Type type)
	{
		MemberSignature = memberSignature;
		Type = type;
	}

	public _003C1ac23baa_002D269b_002D45c9_002Dafeb_002D23fbb2dd0f50_003EDynamicDependencyAttribute(string memberSignature, string typeName, string assemblyName)
	{
		MemberSignature = memberSignature;
		TypeName = typeName;
		AssemblyName = assemblyName;
	}

	public _003C1ac23baa_002D269b_002D45c9_002Dafeb_002D23fbb2dd0f50_003EDynamicDependencyAttribute(_003C1ac23baa_002D269b_002D45c9_002Dafeb_002D23fbb2dd0f50_003EDynamicallyAccessedMemberTypes memberTypes, Type type)
	{
		MemberTypes = memberTypes;
		Type = type;
	}

	public _003C1ac23baa_002D269b_002D45c9_002Dafeb_002D23fbb2dd0f50_003EDynamicDependencyAttribute(_003C1ac23baa_002D269b_002D45c9_002Dafeb_002D23fbb2dd0f50_003EDynamicallyAccessedMemberTypes memberTypes, string typeName, string assemblyName)
	{
		MemberTypes = memberTypes;
		TypeName = typeName;
		AssemblyName = assemblyName;
	}
}
