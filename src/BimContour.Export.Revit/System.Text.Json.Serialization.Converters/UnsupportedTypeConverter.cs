using System.Text.Json.Schema;

namespace System.Text.Json.Serialization.Converters;

internal sealed class UnsupportedTypeConverter<T> : JsonConverter<T>
{
	private readonly string _errorMessage;

	public string ErrorMessage => _errorMessage ?? _003C827fbed1_002Def98_002D4bbe_002D9fdd_002Daec5b94fa338_003ESR.Format(_003C827fbed1_002Def98_002D4bbe_002D9fdd_002Daec5b94fa338_003ESR.SerializeTypeInstanceNotSupported, typeof(T).FullName);

	public UnsupportedTypeConverter(string errorMessage = null)
	{
		_errorMessage = errorMessage;
	}

	public override T Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		throw new NotSupportedException(ErrorMessage);
	}

	public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options)
	{
		throw new NotSupportedException(ErrorMessage);
	}

	internal override JsonSchema GetSchema(JsonNumberHandling _)
	{
		return new JsonSchema
		{
			Comment = "Unsupported .NET type",
			Not = JsonSchema.CreateTrueSchema()
		};
	}
}
