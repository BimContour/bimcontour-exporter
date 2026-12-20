using System;
using System.Threading;

namespace Volo.Abp.Threading;

internal abstract class CancellationTokenProviderBase : ICancellationTokenProvider
{
	public const string CancellationTokenOverrideContextKey = "Volo.Abp.Threading.CancellationToken.Override";

	public abstract CancellationToken Token { get; }

	protected IAmbientScopeProvider<CancellationTokenOverride> CancellationTokenOverrideScopeProvider { get; }

	protected CancellationTokenOverride? OverrideValue => CancellationTokenOverrideScopeProvider.GetValue("Volo.Abp.Threading.CancellationToken.Override");

	protected CancellationTokenProviderBase(IAmbientScopeProvider<CancellationTokenOverride> cancellationTokenOverrideScopeProvider)
	{
		CancellationTokenOverrideScopeProvider = cancellationTokenOverrideScopeProvider;
	}

	public IDisposable Use(CancellationToken cancellationToken)
	{
		return CancellationTokenOverrideScopeProvider.BeginScope("Volo.Abp.Threading.CancellationToken.Override", new CancellationTokenOverride(cancellationToken));
	}
}
