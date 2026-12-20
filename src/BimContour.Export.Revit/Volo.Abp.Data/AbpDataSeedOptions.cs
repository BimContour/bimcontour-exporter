namespace Volo.Abp.Data;

internal class AbpDataSeedOptions
{
	public DataSeedContributorList Contributors { get; }

	public AbpDataSeedOptions()
	{
		Contributors = new DataSeedContributorList();
	}
}
