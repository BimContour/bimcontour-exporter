using Microsoft.IdentityModel.Logging;
using Newtonsoft.Json;

namespace System.IdentityModel.Tokens.Jwt;

internal static class JsonExtensions
{
	private static Serializer _serializer;

	private static Deserializer _deserializer;

	public static Serializer Serializer
	{
		get
		{
			return _serializer;
		}
		set
		{
			if (value == null)
			{
				throw LogHelper.LogExceptionMessage(new ArgumentNullException("value"));
			}
			_serializer = value;
		}
	}

	public static Deserializer Deserializer
	{
		get
		{
			return _deserializer;
		}
		set
		{
			if (value == null)
			{
				throw LogHelper.LogExceptionMessage(new ArgumentNullException("value"));
			}
			_deserializer = value;
		}
	}

	static JsonExtensions()
	{
		_serializer = JsonConvert.SerializeObject;
		_deserializer = JsonConvert.DeserializeObject;
	}

	public static string SerializeToJson(object value)
	{
		return Serializer(value);
	}

	public static T DeserializeFromJson<T>(string jsonString) where T : class
	{
		return Deserializer(jsonString, typeof(T)) as T;
	}

	public static JwtHeader DeserializeJwtHeader(string jsonString)
	{
		return Deserializer(jsonString, typeof(JwtHeader)) as JwtHeader;
	}

	public static JwtPayload DeserializeJwtPayload(string jsonString)
	{
		return Deserializer(jsonString, typeof(JwtPayload)) as JwtPayload;
	}
}
