namespace Volo.Abp.Internal.Telemetry.Constants;

internal static class AbpPlatformUrls
{
	public static string AbpTelemetryApiUrlProduction = "https://telemetry.abp.io/";

	public static string AbpTelemetryApiUrlDevelopment = "https://localhost:44393/";

	public static string AbpTelemetryApiUrl
	{
		get
		{
			return AbpTelemetryApiUrlProduction;
		}
		set
		{
			AbpTelemetryApiUrlProduction = value;
		}
	}
}
