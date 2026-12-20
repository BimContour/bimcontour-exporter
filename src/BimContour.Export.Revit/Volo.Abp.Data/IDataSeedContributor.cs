using System.Threading.Tasks;

namespace Volo.Abp.Data;

internal interface IDataSeedContributor
{
	Task SeedAsync(DataSeedContext context);
}
