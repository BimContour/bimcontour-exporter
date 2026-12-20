using System;
using System.Text.Json;

namespace Volo.Abp.Internal.Telemetry.Activity;

internal static class TelemetryJsonExtensions
{
	internal static string? GetStringOrNull(JsonElement element, string propertyName)
	{
		if (!element.TryGetProperty(propertyName, out var value))
		{
			return null;
		}
		return value.GetString() ?? null;
	}

	internal static bool? GetBooleanOrNull(JsonElement element, string propertyName)
	{
		if (element.TryGetProperty(propertyName, out var value) && bool.TryParse(value.GetString(), out var result))
		{
			return result;
		}
		return null;
	}

	internal static DateTimeOffset? GetDateTimeOffsetOrNull(JsonElement element, string propertyName)
	{
		if (element.TryGetProperty(propertyName, out var value) && DateTimeOffset.TryParse(value.GetString(), out var result))
		{
			return result;
		}
		return null;
	}
}
