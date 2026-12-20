using System;
using System.Threading;
using System.Threading.Tasks;

namespace Volo.Abp.Uow;

internal interface ITransactionApi : IDisposable
{
	Task CommitAsync(CancellationToken cancellationToken = default(CancellationToken));
}
