using System;
using System.Threading;

namespace Microsoft.Extensions.Hosting;

[Obsolete("IApplicationLifetime has been deprecated. Use Microsoft.Extensions.Hosting.IHostApplicationLifetime instead.")]
internal interface IApplicationLifetime
{
	CancellationToken ApplicationStarted { get; }

	CancellationToken ApplicationStopping { get; }

	CancellationToken ApplicationStopped { get; }

	void StopApplication();
}
