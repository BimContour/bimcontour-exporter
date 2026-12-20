using System;

namespace Volo.Abp.Tracing;

internal interface ICorrelationIdProvider
{
	string? Get();

	IDisposable Change(string? correlationId);
}
