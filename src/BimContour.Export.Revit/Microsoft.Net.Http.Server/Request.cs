using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Security.Claims;
using System.Security.Cryptography.X509Certificates;
using System.Security.Principal;
using System.Threading;
using System.Threading.Tasks;

namespace Microsoft.Net.Http.Server;

internal sealed class Request
{
	private NativeRequestContext _nativeRequestContext;

	private X509Certificate2 _clientCert;

	private BoundaryType _contentBoundaryType;

	private long? _contentLength;

	private Stream _nativeStream;

	private SocketAddress _localEndPoint;

	private SocketAddress _remoteEndPoint;

	private bool _isDisposed;

	internal ulong UConnectionId { get; }

	public long ConnectionId => (long)UConnectionId;

	internal ulong RequestId { get; }

	private SslStatus SslStatus { get; }

	private RequestContext RequestContext { get; }

	public string QueryString { get; }

	public long? ContentLength
	{
		get
		{
			if (_contentBoundaryType == BoundaryType.None)
			{
				if (string.Equals("chunked", ((string?)Headers["Transfer-Encoding"])?.Trim(), StringComparison.OrdinalIgnoreCase))
				{
					_contentBoundaryType = BoundaryType.Chunked;
				}
				else
				{
					string text = Headers["Content-Length"];
					if (text != null && long.TryParse(text.Trim(), NumberStyles.None, CultureInfo.InvariantCulture.NumberFormat, out var result))
					{
						_contentBoundaryType = BoundaryType.ContentLength;
						_contentLength = result;
					}
					else
					{
						_contentBoundaryType = BoundaryType.Invalid;
					}
				}
			}
			return _contentLength;
		}
	}

	public HeaderCollection Headers { get; }

	internal HttpApi.HTTP_VERB KnownMethod { get; }

	internal bool IsHeadMethod => KnownMethod == HttpApi.HTTP_VERB.HttpVerbHEAD;

	public string Method { get; }

	public Stream Body
	{
		get
		{
			if (_nativeStream == null)
			{
				_nativeStream = (HasEntityBody ? new RequestStream(RequestContext) : Stream.Null);
			}
			return _nativeStream;
		}
	}

	public string PathBase { get; }

	public string Path { get; }

	public bool IsHttps => SslStatus != SslStatus.Insecure;

	public string RawUrl { get; }

	public Version ProtocolVersion { get; }

	public bool HasEntityBody
	{
		get
		{
			if (!ContentLength.HasValue || ContentLength.Value <= 0 || _contentBoundaryType != BoundaryType.ContentLength)
			{
				return _contentBoundaryType == BoundaryType.Chunked;
			}
			return true;
		}
	}

	private SocketAddress RemoteEndPoint
	{
		get
		{
			if (_remoteEndPoint == null)
			{
				_remoteEndPoint = _nativeRequestContext.GetRemoteEndPoint();
			}
			return _remoteEndPoint;
		}
	}

	private SocketAddress LocalEndPoint
	{
		get
		{
			if (_localEndPoint == null)
			{
				_localEndPoint = _nativeRequestContext.GetLocalEndPoint();
			}
			return _localEndPoint;
		}
	}

	public IPAddress RemoteIpAddress => RemoteEndPoint.GetIPAddress();

	public IPAddress LocalIpAddress => LocalEndPoint.GetIPAddress();

	public int RemotePort => RemoteEndPoint.GetPort();

	public int LocalPort => LocalEndPoint.GetPort();

	public string Scheme
	{
		get
		{
			if (!IsHttps)
			{
				return "http";
			}
			return "https";
		}
	}

	internal bool IsUpgradable
	{
		get
		{
			if (!HasEntityBody)
			{
				return ComNetOS.IsWin8orLater;
			}
			return false;
		}
	}

	public string ContentType => Headers["Content-Type"];

	internal ClaimsPrincipal User { get; }

	internal Request(RequestContext requestContext, NativeRequestContext nativeRequestContext)
	{
		RequestContext = requestContext;
		_nativeRequestContext = nativeRequestContext;
		_contentBoundaryType = BoundaryType.None;
		RequestId = nativeRequestContext.RequestId;
		UConnectionId = nativeRequestContext.ConnectionId;
		SslStatus = nativeRequestContext.SslStatus;
		KnownMethod = nativeRequestContext.VerbId;
		Method = _nativeRequestContext.GetVerb();
		RawUrl = nativeRequestContext.GetRawUrl();
		CookedUrl cookedUrl = nativeRequestContext.GetCookedUrl();
		QueryString = cookedUrl.GetQueryString() ?? string.Empty;
		UrlPrefix prefix = requestContext.Server.Settings.UrlPrefixes.GetPrefix((int)nativeRequestContext.UrlContext);
		string text = RequestUriBuilder.DecodeAndUnescapePath(_nativeRequestContext.GetRawUrlInBytes());
		if (KnownMethod == HttpApi.HTTP_VERB.HttpVerbOPTIONS && string.Equals(RawUrl, "*", StringComparison.Ordinal))
		{
			PathBase = string.Empty;
			Path = string.Empty;
		}
		else if (text.Length == prefix.Path.Length - 1)
		{
			PathBase = text;
			Path = string.Empty;
		}
		else
		{
			PathBase = text.Substring(0, prefix.Path.Length - 1);
			Path = text.Substring(prefix.Path.Length - 1);
		}
		ProtocolVersion = _nativeRequestContext.GetVersion();
		Headers = new HeaderCollection(new RequestHeaders(_nativeRequestContext));
		User = nativeRequestContext.GetUser();
		_nativeRequestContext.ReleasePins();
	}

	public async Task<X509Certificate2> GetClientCertificateAsync(CancellationToken cancellationToken = default(CancellationToken))
	{
		if (SslStatus == SslStatus.Insecure)
		{
			return null;
		}
		if (_clientCert != null)
		{
			return _clientCert;
		}
		cancellationToken.ThrowIfCancellationRequested();
		ClientCertLoader certLoader = new ClientCertLoader(RequestContext, cancellationToken);
		try
		{
			await certLoader.LoadClientCertificateAsync().SupressContext();
			if (certLoader.ClientCert != null)
			{
				_clientCert = certLoader.ClientCert;
			}
		}
		catch (Exception)
		{
			certLoader?.Dispose();
			throw;
		}
		return _clientCert;
	}

	internal uint GetChunks(ref int dataChunkIndex, ref uint dataChunkOffset, byte[] buffer, int offset, int size)
	{
		return _nativeRequestContext.GetChunks(ref dataChunkIndex, ref dataChunkOffset, buffer, offset, size);
	}

	internal void Dispose()
	{
		_isDisposed = true;
		_nativeRequestContext.Dispose();
		(User?.Identity as WindowsIdentity)?.Dispose();
		if (_nativeStream != null)
		{
			_nativeStream.Dispose();
		}
	}

	private void CheckDisposed()
	{
		if (_isDisposed)
		{
			throw new ObjectDisposedException(GetType().FullName);
		}
	}

	internal void SwitchToOpaqueMode()
	{
		if (_nativeStream == null || _nativeStream == Stream.Null)
		{
			_nativeStream = new RequestStream(RequestContext);
		}
	}
}
