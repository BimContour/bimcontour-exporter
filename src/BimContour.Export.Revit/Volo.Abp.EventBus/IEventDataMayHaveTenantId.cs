using System;

namespace Volo.Abp.EventBus;

internal interface IEventDataMayHaveTenantId
{
	bool IsMultiTenant(out Guid? tenantId);
}
