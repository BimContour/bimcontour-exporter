using System;
using BimContour.Export.Revit.Dtos.Analysis.MatrixColissionDto;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace BimContour.Export.Revit.Utils.Converters;

public class CollisionResponsibleJsonConverter : JsonConverter<CollisionResponsibleDto>
{
	public override CollisionResponsibleDto ReadJson(JsonReader reader, Type objectType, CollisionResponsibleDto existingValue, bool hasExistingValue, JsonSerializer serializer)
	{
		if (reader.TokenType == JsonToken.Null)
		{
			return null;
		}
		if (reader.TokenType == JsonToken.String)
		{
			string text = reader.Value as string;
			if (!string.IsNullOrWhiteSpace(text))
			{
				return new CollisionResponsibleDto
				{
					Name = text
				};
			}
			return null;
		}
		JObject jObject = JObject.Load(reader);
		return new CollisionResponsibleDto
		{
			Id = (jObject["id"]?.ToObject<Guid?>() ?? jObject["Id"]?.ToObject<Guid?>()),
			Name = (jObject["name"]?.ToObject<string>() ?? jObject["Name"]?.ToObject<string>())
		};
	}

	public override void WriteJson(JsonWriter writer, CollisionResponsibleDto value, JsonSerializer serializer)
	{
		if (value == null)
		{
			writer.WriteNull();
			return;
		}
		writer.WriteStartObject();
		writer.WritePropertyName("id");
		if (value.Id.HasValue)
		{
			writer.WriteValue(value.Id.Value);
		}
		else
		{
			writer.WriteNull();
		}
		writer.WritePropertyName("name");
		writer.WriteValue(value.Name);
		writer.WriteEndObject();
	}
}
