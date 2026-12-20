using System.Threading;
using System.Threading.Tasks;

namespace Volo.Abp.Uow;

internal interface ISupportsRollback
{
	Task RollbackAsync(CancellationToken cancellationToken = default(CancellationToken));
}
