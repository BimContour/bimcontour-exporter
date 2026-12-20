namespace Volo.Abp.Data;

internal class AbpConnectionStringCheckResult
{
	public bool Connected { get; set; }

	public bool DatabaseExists { get; set; }
}
