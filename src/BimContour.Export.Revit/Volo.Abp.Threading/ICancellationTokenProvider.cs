using System;
using System.Threading;

namespace Volo.Abp.Threading;

internal interface ICancellationTokenProvider
{
	CancellationToken Token { get; }

	IDisposable Use(CancellationToken cancellationToken);
}
