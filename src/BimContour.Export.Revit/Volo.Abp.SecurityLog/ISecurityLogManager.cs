using System;
using System.Threading.Tasks;

namespace Volo.Abp.SecurityLog;

internal interface ISecurityLogManager
{
	Task SaveAsync(Action<SecurityLogInfo>? saveAction = null);
}
