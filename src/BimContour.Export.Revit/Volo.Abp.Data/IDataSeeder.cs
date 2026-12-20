using System.Threading.Tasks;

namespace Volo.Abp.Data;

internal interface IDataSeeder
{
	Task SeedAsync(DataSeedContext context);
}
