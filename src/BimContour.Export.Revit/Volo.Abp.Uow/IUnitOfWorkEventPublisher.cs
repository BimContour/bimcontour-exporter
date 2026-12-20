using System.Collections.Generic;
using System.Threading.Tasks;

namespace Volo.Abp.Uow;

internal interface IUnitOfWorkEventPublisher
{
	Task PublishLocalEventsAsync(IEnumerable<UnitOfWorkEventRecord> localEvents);

	Task PublishDistributedEventsAsync(IEnumerable<UnitOfWorkEventRecord> distributedEvents);
}
