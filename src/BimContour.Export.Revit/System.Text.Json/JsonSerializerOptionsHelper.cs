using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace System.Text.Json;

internal static class JsonSerializerOptionsHelper
{
	public static JsonSerializerOptions Create(JsonSerializerOptions baseOptions, JsonConverter removeConverter, params JsonConverter[] addConverters)
	{
		return Create(baseOptions, (JsonConverter x) => x == removeConverter, addConverters);
	}

	public static JsonSerializerOptions Create(JsonSerializerOptions baseOptions, Func<JsonConverter, bool> removeConverterPredicate, params JsonConverter[] addConverters)
	{
		JsonSerializerOptions jsonSerializerOptions = new JsonSerializerOptions(baseOptions);
		jsonSerializerOptions.Converters.RemoveAll(removeConverterPredicate);
		jsonSerializerOptions.Converters.AddIfNotContains(addConverters);
		return jsonSerializerOptions;
	}
}
