using System.Threading.Tasks;

namespace Volo.Abp.Data;

internal interface IConnectionStringChecker
{
	Task<AbpConnectionStringCheckResult> CheckAsync(string connectionString);
}
