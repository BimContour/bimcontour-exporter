using System.Threading;
using System.Threading.Tasks;

namespace Volo.Abp.Uow;

internal interface ISupportsSavingChanges
{
	Task SaveChangesAsync(CancellationToken cancellationToken = default(CancellationToken));
}
