namespace Volo.Abp.Data;

internal static class AbpCommonDbProperties
{
	public static string DbTablePrefix { get; set; } = "Abp";

	public static string? DbSchema { get; set; } = null;
}
