using System.Threading.Tasks;

namespace Volo.Abp.SecurityLog;

internal interface ISecurityLogStore
{
	Task SaveAsync(SecurityLogInfo securityLogInfo);
}
