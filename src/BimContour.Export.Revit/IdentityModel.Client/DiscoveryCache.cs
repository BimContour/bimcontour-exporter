using System;
using System.Net.Http;
using System.Threading.Tasks;
using IdentityModel.Internal;

namespace IdentityModel.Client;

internal class DiscoveryCache : IDiscoveryCache
{
	private DateTime _nextReload = DateTime.MinValue;

	private AsyncLazy<DiscoveryDocumentResponse> _lazyResponse;

	private readonly DiscoveryPolicy _policy;

	private readonly Func<HttpMessageInvoker> _getHttpClient;

	private readonly string _authority;

	public TimeSpan CacheDuration { get; set; } = TimeSpan.FromHours(24.0);

	public DiscoveryCache(string authority, DiscoveryPolicy policy = null)
	{
		_authority = authority;
		_policy = policy ?? new DiscoveryPolicy();
		_getHttpClient = () => new HttpClient();
	}

	public DiscoveryCache(string authority, Func<HttpMessageInvoker> httpClientFunc, DiscoveryPolicy policy = null)
	{
		_authority = authority;
		_policy = policy ?? new DiscoveryPolicy();
		_getHttpClient = httpClientFunc ?? throw new ArgumentNullException("httpClientFunc");
	}

	public Task<DiscoveryDocumentResponse> GetAsync()
	{
		if (_nextReload <= DateTime.UtcNow)
		{
			Refresh();
		}
		return _lazyResponse.Value;
	}

	public void Refresh()
	{
		_lazyResponse = new AsyncLazy<DiscoveryDocumentResponse>(GetResponseAsync);
	}

	private async Task<DiscoveryDocumentResponse> GetResponseAsync()
	{
		DiscoveryDocumentResponse discoveryDocumentResponse = await _getHttpClient().GetDiscoveryDocumentAsync(new DiscoveryDocumentRequest
		{
			Address = _authority,
			Policy = _policy
		}).ConfigureAwait();
		if (discoveryDocumentResponse.IsError)
		{
			Refresh();
			_nextReload = DateTime.MinValue;
		}
		else
		{
			_nextReload = DateTime.UtcNow.Add(CacheDuration);
		}
		return discoveryDocumentResponse;
	}
}
