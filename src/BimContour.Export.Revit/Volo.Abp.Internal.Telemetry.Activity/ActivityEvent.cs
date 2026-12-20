using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace Volo.Abp.Internal.Telemetry.Activity;

internal class ActivityEvent : Dictionary<string, object?>
{
	public ActivityEvent()
	{
		base["Id"] = Guid.NewGuid();
		base["Time"] = DateTimeOffset.UtcNow;
	}

	public ActivityEvent(string activityName, string? details = null)
		: this()
	{
		Check.NotNullOrWhiteSpace(activityName, "activityName");
		base["ActivityName"] = activityName;
		base["ActivityDetails"] = details;
	}

	public bool HasSolutionInfo()
	{
		return ContainsKey("HasSolutionInfo");
	}

	public bool HasDeviceInfo()
	{
		return ContainsKey("HasDeviceInfo");
	}

	public bool HasProjectInfo()
	{
		return ContainsKey("HasProjectInfo");
	}

	public T Get<T>(string key)
	{
		if (!TryConvert<T>(key, out var result))
		{
			return default;
		}
		return result;
	}

	public bool TryGetValue<T>(string key, out T value)
	{
		return TryConvert<T>(key, out value);
	}

	private bool TryConvert<T>(string key, out T result)
	{
		result = default;
		if (!base.TryGetValue(key, out object value) || value == null)
		{
			return false;
		}
		try
		{
			if (value is T val)
			{
				result = val;
				return true;
			}
			if (value is JsonElement element)
			{
				value = ExtractFromJsonElement(element);
				if (value == null)
				{
					return false;
				}
			}
			Type typeFromHandle = typeof(T);
			Type type = Nullable.GetUnderlyingType(typeFromHandle) ?? typeFromHandle;
			if (type.IsEnum)
			{
				if (value is string value2)
				{
					result = (T)Enum.Parse(type, value2, ignoreCase: true);
				}
				else if (value is int value3)
				{
					result = (T)Enum.ToObject(type, value3);
				}
				return true;
			}
			if (type == typeof(Dictionary<string, object>[]))
			{
				result = (T)value;
				return true;
			}
			if (type == typeof(Guid))
			{
				result = (T)(object)Guid.Parse(value.ToString());
				return true;
			}
			if (type == typeof(DateTimeOffset))
			{
				result = (T)(object)DateTimeOffset.Parse(value.ToString());
				return true;
			}
			result = (T)Convert.ChangeType(value, type);
			return true;
		}
		catch
		{
			return false;
		}
	}

	private static object? ExtractFromJsonElement(JsonElement element)
	{
		return element.ValueKind switch
		{
			JsonValueKind.String => (object?)element.GetString(), 
			JsonValueKind.Number => element.GetInt32(), 
			JsonValueKind.True => true, 
			JsonValueKind.False => false, 
			JsonValueKind.Null => null, 
			JsonValueKind.Array => (from item in element.EnumerateArray()
				select (item.ValueKind == JsonValueKind.Object) ? item.EnumerateObject().ToDictionary((JsonProperty prop) => prop.Name, (JsonProperty prop) => ExtractFromJsonElement(prop.Value)) : new Dictionary<string, object> { 
				{
					"value",
					ExtractFromJsonElement(item)
				} }).ToArray(), 
			JsonValueKind.Object => element.EnumerateObject().ToDictionary((JsonProperty prop) => prop.Name, (JsonProperty prop) => ExtractFromJsonElement(prop.Value)), 
			_ => element.ToString(), 
		};
	}
}
