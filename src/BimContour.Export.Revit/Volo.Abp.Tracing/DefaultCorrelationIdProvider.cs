using System;
using System.Threading;
using Volo.Abp.DependencyInjection;

namespace Volo.Abp.Tracing;

internal class DefaultCorrelationIdProvider : ICorrelationIdProvider, ISingletonDependency
{
	private readonly AsyncLocal<string?> _currentCorrelationId = new AsyncLocal<string>();

	private string? CorrelationId => _currentCorrelationId.Value;

	public virtual string? Get()
	{
		return CorrelationId;
	}

	public virtual IDisposable Change(string? correlationId)
	{
		string parent = CorrelationId;
		_currentCorrelationId.Value = correlationId;
		return new DisposeAction(() =>
		{
			_currentCorrelationId.Value = parent;
		});
	}
}
