using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;
using IdentityModel.OidcClient.Results;

namespace IdentityModel.OidcClient;

internal class RefreshTokenDelegatingHandler : DelegatingHandler
{
	private readonly SemaphoreSlim _lock = new SemaphoreSlim(1, 1);

	private readonly OidcClient _oidcClient;

	private string _accessToken;

	private string _refreshToken;

	private bool _disposed;

	public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(5.0);

	public string AccessToken
	{
		get
		{
			if (_lock.Wait(Timeout))
			{
				try
				{
					return _accessToken;
				}
				finally
				{
					_lock.Release();
				}
			}
			return null;
		}
	}

	public string RefreshToken
	{
		get
		{
			if (_lock.Wait(Timeout))
			{
				try
				{
					return _refreshToken;
				}
				finally
				{
					_lock.Release();
				}
			}
			return null;
		}
	}

	public event EventHandler<TokenRefreshedEventArgs> TokenRefreshed = delegate
	{
	};

	public RefreshTokenDelegatingHandler(OidcClient oidcClient, string accessToken, string refreshToken, HttpMessageHandler innerHandler = null)
	{
		_oidcClient = oidcClient ?? throw new ArgumentNullException("oidcClient");
		if (refreshToken.IsMissing())
		{
			throw new ArgumentNullException("refreshToken");
		}
		_refreshToken = refreshToken;
		if (accessToken.IsMissing())
		{
			throw new ArgumentNullException("accessToken");
		}
		_accessToken = accessToken;
		if (innerHandler != null)
		{
			InnerHandler = innerHandler;
		}
	}

	protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		if ((await GetAccessTokenAsync(cancellationToken)).IsMissing() && !(await RefreshTokensAsync(cancellationToken)))
		{
			return new HttpResponseMessage(HttpStatusCode.Unauthorized)
			{
				RequestMessage = request
			};
		}
		request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", AccessToken);
		HttpResponseMessage response = await base.SendAsync(request, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		if (response.StatusCode != HttpStatusCode.Unauthorized)
		{
			return response;
		}
		if (!(await RefreshTokensAsync(cancellationToken)))
		{
			return response;
		}
		response.Dispose();
		request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", AccessToken);
		return await base.SendAsync(request, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && !_disposed)
		{
			_disposed = true;
			_lock.Dispose();
		}
		base.Dispose(disposing);
	}

	private async Task<bool> RefreshTokensAsync(CancellationToken cancellationToken)
	{
		string refreshToken = RefreshToken;
		if (refreshToken.IsMissing())
		{
			return false;
		}
		if (await _lock.WaitAsync(Timeout, cancellationToken).ConfigureAwait(continueOnCapturedContext: false))
		{
			try
			{
				RefreshTokenResult response = await _oidcClient.RefreshTokenAsync(refreshToken, null, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				if (!response.IsError)
				{
					_accessToken = response.AccessToken;
					if (!response.RefreshToken.IsMissing())
					{
						_refreshToken = response.RefreshToken;
					}
					Task.Run(() =>
					{
						Delegate[] invocationList = TokenRefreshed.GetInvocationList();
						for (int i = 0; i < invocationList.Length; i++)
						{
							EventHandler<TokenRefreshedEventArgs> eventHandler = (EventHandler<TokenRefreshedEventArgs>)invocationList[i];
							try
							{
								eventHandler(this, new TokenRefreshedEventArgs(response.AccessToken, response.RefreshToken, response.ExpiresIn));
							}
							catch
							{
							}
						}
					}).ConfigureAwait(continueOnCapturedContext: false);
					return true;
				}
			}
			finally
			{
				_lock.Release();
			}
		}
		return false;
	}

	private async Task<string> GetAccessTokenAsync(CancellationToken cancellationToken)
	{
		if (await _lock.WaitAsync(Timeout, cancellationToken).ConfigureAwait(continueOnCapturedContext: false))
		{
			try
			{
				return _accessToken;
			}
			finally
			{
				_lock.Release();
			}
		}
		return null;
	}
}
