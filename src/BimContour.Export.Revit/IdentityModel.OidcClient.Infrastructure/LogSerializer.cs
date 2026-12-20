using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace IdentityModel.OidcClient.Infrastructure;

internal static class LogSerializer
{
	public static bool Enabled;

	private static readonly JsonSerializerSettings jsonSettings;

	static LogSerializer()
	{
		Enabled = true;
		jsonSettings = new JsonSerializerSettings
		{
			NullValueHandling = NullValueHandling.Ignore,
			DateFormatHandling = DateFormatHandling.IsoDateFormat,
			Formatting = Formatting.Indented
		};
		jsonSettings.Converters.Add(new StringEnumConverter());
	}

	public static string Serialize(object logObject)
	{
		if (!Enabled)
		{
			return "Logging has been disabled";
		}
		return JsonConvert.SerializeObject(logObject, jsonSettings);
	}
}
