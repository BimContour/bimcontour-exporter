using System.Threading;

namespace Volo.Abp.Threading;

internal static class CancellationTokenProviderExtensions
{
	public static CancellationToken FallbackToProvider(this ICancellationTokenProvider provider, CancellationToken prefferedValue = default(CancellationToken))
	{
		if (!(prefferedValue == default(CancellationToken)) && !(prefferedValue == CancellationToken.None))
		{
			return prefferedValue;
		}
		return provider.Token;
	}
}
