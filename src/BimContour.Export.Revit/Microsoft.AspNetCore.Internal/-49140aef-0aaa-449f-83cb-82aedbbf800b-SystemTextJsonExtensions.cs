using System.IO;
using System.Text.Json;

namespace Microsoft.AspNetCore.Internal;

internal static class _003C49140aef_002D0aaa_002D449f_002D83cb_002D82aedbbf800b_003ESystemTextJsonExtensions
{
	public static bool CheckRead(this ref Utf8JsonReader reader)
	{
		if (!reader.Read())
		{
			throw new InvalidDataException("Unexpected end when reading JSON.");
		}
		return true;
	}

	public static void EnsureObjectStart(this ref Utf8JsonReader reader)
	{
		if (reader.TokenType != JsonTokenType.StartObject)
		{
			throw new InvalidDataException("Unexpected JSON Token Type '" + GetTokenString(ref reader) + "'. Expected a JSON Object.");
		}
	}

	public static string GetTokenString(this ref Utf8JsonReader reader)
	{
		return GetTokenString(reader.TokenType);
	}

	public static string GetTokenString(JsonTokenType tokenType)
	{
		return tokenType switch
		{
			JsonTokenType.StartObject => "Object", 
			JsonTokenType.StartArray => "Array", 
			JsonTokenType.PropertyName => "Property", 
			_ => tokenType.ToString(), 
		};
	}

	public static void EnsureArrayStart(this ref Utf8JsonReader reader)
	{
		if (reader.TokenType != JsonTokenType.StartArray)
		{
			throw new InvalidDataException("Unexpected JSON Token Type '" + GetTokenString(ref reader) + "'. Expected a JSON Array.");
		}
	}

	public static bool ReadAsBoolean(this ref Utf8JsonReader reader, string propertyName)
	{
		reader.Read();
		return reader.TokenType switch
		{
			JsonTokenType.False => false, 
			JsonTokenType.True => true, 
			_ => throw new InvalidDataException("Expected '" + propertyName + "' to be true or false."), 
		};
	}

	public static string ReadAsString(this ref Utf8JsonReader reader, string propertyName)
	{
		reader.Read();
		if (reader.TokenType != JsonTokenType.String)
		{
			throw new InvalidDataException($"Expected '{propertyName}' to be of type {JsonTokenType.String}.");
		}
		return reader.GetString();
	}

	public static int? ReadAsInt32(this ref Utf8JsonReader reader, string propertyName)
	{
		reader.Read();
		if (reader.TokenType == JsonTokenType.Null)
		{
			return null;
		}
		if (reader.TokenType != JsonTokenType.Number)
		{
			throw new InvalidDataException($"Expected '{propertyName}' to be of type {JsonTokenType.Number}.");
		}
		return reader.GetInt32();
	}

	public static long? ReadAsInt64(this ref Utf8JsonReader reader, string propertyName)
	{
		reader.Read();
		if (reader.TokenType == JsonTokenType.Null)
		{
			return null;
		}
		if (reader.TokenType != JsonTokenType.Number)
		{
			throw new InvalidDataException($"Expected '{propertyName}' to be of type {JsonTokenType.Number}.");
		}
		return reader.GetInt64();
	}
}
