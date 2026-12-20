using System;
using System.Diagnostics.CodeAnalysis;

namespace Newtonsoft.Json.Converters;

[_003C8b49fe53_002D8c3d_002D48f9_002Db341_002Dcaeedeff32a2_003ERequiresUnreferencedCode("Newtonsoft.Json relies on reflection over types that may be removed when trimming.")]
[_003C8b49fe53_002D8c3d_002D48f9_002Db341_002Dcaeedeff32a2_003ERequiresDynamicCode("Newtonsoft.Json relies on dynamically creating types that may not be available with Ahead of Time compilation.")]
internal abstract class CustomCreationConverter<T> : JsonConverter
{
	public override bool CanWrite => false;

	public override void WriteJson(JsonWriter writer, object? value, JsonSerializer serializer)
	{
		throw new NotSupportedException("CustomCreationConverter should only be used while deserializing.");
	}

	public override object? ReadJson(JsonReader reader, Type objectType, object? existingValue, JsonSerializer serializer)
	{
		if (reader.TokenType == JsonToken.Null)
		{
			return null;
		}
		T val = Create(objectType);
		if (val == null)
		{
			throw new JsonSerializationException("No object created.");
		}
		serializer.Populate(reader, val);
		return val;
	}

	public abstract T Create(Type objectType);

	public override bool CanConvert(Type objectType)
	{
		return typeof(T).IsAssignableFrom(objectType);
	}
}
