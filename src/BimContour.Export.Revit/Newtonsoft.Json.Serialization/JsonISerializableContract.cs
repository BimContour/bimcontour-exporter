using System;
using System.Diagnostics.CodeAnalysis;

namespace Newtonsoft.Json.Serialization;

public class JsonISerializableContract : JsonContainerContract
{
	public ObjectConstructor<object>? ISerializableCreator { get; set; }

	[_003C8b49fe53_002D8c3d_002D48f9_002Db341_002Dcaeedeff32a2_003ERequiresUnreferencedCode("Newtonsoft.Json relies on reflection over types that may be removed when trimming.")]
	[_003C8b49fe53_002D8c3d_002D48f9_002Db341_002Dcaeedeff32a2_003ERequiresDynamicCode("Newtonsoft.Json relies on dynamically creating types that may not be available with Ahead of Time compilation.")]
	public JsonISerializableContract(Type underlyingType)
		: base(underlyingType)
	{
		ContractType = JsonContractType.Serializable;
	}
}
