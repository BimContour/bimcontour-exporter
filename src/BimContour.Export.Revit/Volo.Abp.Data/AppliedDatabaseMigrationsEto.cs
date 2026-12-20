using System;
using Volo.Abp.EventBus;

namespace Volo.Abp.Data;

[Serializable]
[EventName("abp.data.applied_database_migrations")]
internal class AppliedDatabaseMigrationsEto
{
	public string DatabaseName { get; set; }

	public Guid? TenantId { get; set; }
}
