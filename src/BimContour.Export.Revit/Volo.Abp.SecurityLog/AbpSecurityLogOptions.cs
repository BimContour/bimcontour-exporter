namespace Volo.Abp.SecurityLog;

internal class AbpSecurityLogOptions
{
	public bool IsEnabled { get; set; }

	public string? ApplicationName { get; set; }

	public AbpSecurityLogOptions()
	{
		IsEnabled = true;
	}
}
