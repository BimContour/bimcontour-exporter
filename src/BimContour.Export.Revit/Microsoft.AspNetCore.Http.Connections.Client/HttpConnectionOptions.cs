using System;
using System.Collections.Generic;
using System.IO.Pipelines;
using System.Net;
using System.Net.Http;
using System.Net.WebSockets;
using System.Runtime.Versioning;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Connections;
using Microsoft.AspNetCore.Shared;

namespace Microsoft.AspNetCore.Http.Connections.Client;

internal class HttpConnectionOptions
{
	private IDictionary<string?, string?>? _headers;

	private X509CertificateCollection? _clientCertificates;

	private CookieContainer? _cookies;

	private ICredentials? _credentials;

	private IWebProxy? _proxy;

	private bool? _useDefaultCredentials;

	private Action<ClientWebSocketOptions?>? _webSocketConfiguration;

	private PipeOptions? _transportPipeOptions;

	private PipeOptions? _appPipeOptions;

	private long _transportMaxBufferSize;

	private long _applicationMaxBufferSize;

	private const int DefaultBufferSize = 1048576;

	public Func<HttpMessageHandler, HttpMessageHandler>? HttpMessageHandlerFactory { get; set; }

	public Func<WebSocketConnectionContext, CancellationToken, ValueTask<WebSocket>>? WebSocketFactory { get; set; }

	public IDictionary<string, string> Headers
	{
		get
		{
			return _headers;
		}
		set
		{
			_headers = value ?? throw new ArgumentNullException("value");
		}
	}

	public long TransportMaxBufferSize
	{
		get
		{
			return _transportMaxBufferSize;
		}
		set
		{
			_003C8d1b3afd_002D3739_002D4764_002Da95a_002Dbbad9fb63b8d_003EArgumentOutOfRangeThrowHelper.ThrowIfNegative(value, "value");
			_transportMaxBufferSize = value;
		}
	}

	public long ApplicationMaxBufferSize
	{
		get
		{
			return _applicationMaxBufferSize;
		}
		set
		{
			_003C8d1b3afd_002D3739_002D4764_002Da95a_002Dbbad9fb63b8d_003EArgumentOutOfRangeThrowHelper.ThrowIfNegative(value, "value");
			_applicationMaxBufferSize = value;
		}
	}

	internal PipeOptions TransportPipeOptions => _transportPipeOptions ?? (_transportPipeOptions = new PipeOptions(null, pauseWriterThreshold: TransportMaxBufferSize, resumeWriterThreshold: TransportMaxBufferSize / 2, readerScheduler: PipeScheduler.ThreadPool, writerScheduler: null, minimumSegmentSize: -1, useSynchronizationContext: false));

	internal PipeOptions AppPipeOptions => _appPipeOptions ?? (_appPipeOptions = new PipeOptions(null, pauseWriterThreshold: ApplicationMaxBufferSize, resumeWriterThreshold: ApplicationMaxBufferSize / 2, readerScheduler: PipeScheduler.ThreadPool, writerScheduler: null, minimumSegmentSize: -1, useSynchronizationContext: false));

	[_003C8d1b3afd_002D3739_002D4764_002Da95a_002Dbbad9fb63b8d_003EUnsupportedOSPlatform("browser")]
	public X509CertificateCollection? ClientCertificates
	{
		get
		{
			ThrowIfUnsupportedPlatform();
			return _clientCertificates;
		}
		set
		{
			ThrowIfUnsupportedPlatform();
			_clientCertificates = value ?? throw new ArgumentNullException("value");
		}
	}

	[_003C8d1b3afd_002D3739_002D4764_002Da95a_002Dbbad9fb63b8d_003EUnsupportedOSPlatform("browser")]
	public CookieContainer Cookies
	{
		get
		{
			ThrowIfUnsupportedPlatform();
			return _cookies;
		}
		set
		{
			ThrowIfUnsupportedPlatform();
			_cookies = value ?? throw new ArgumentNullException("value");
		}
	}

	public Uri? Url { get; set; }

	public HttpTransportType Transports { get; set; }

	public bool SkipNegotiation { get; set; }

	public Func<Task<string?>>? AccessTokenProvider { get; set; }

	public TimeSpan CloseTimeout { get; set; } = TimeSpan.FromSeconds(5.0);

	[_003C8d1b3afd_002D3739_002D4764_002Da95a_002Dbbad9fb63b8d_003EUnsupportedOSPlatform("browser")]
	public ICredentials? Credentials
	{
		get
		{
			ThrowIfUnsupportedPlatform();
			return _credentials;
		}
		set
		{
			ThrowIfUnsupportedPlatform();
			_credentials = value;
		}
	}

	[_003C8d1b3afd_002D3739_002D4764_002Da95a_002Dbbad9fb63b8d_003EUnsupportedOSPlatform("browser")]
	public IWebProxy? Proxy
	{
		get
		{
			ThrowIfUnsupportedPlatform();
			return _proxy;
		}
		set
		{
			ThrowIfUnsupportedPlatform();
			_proxy = value;
		}
	}

	[_003C8d1b3afd_002D3739_002D4764_002Da95a_002Dbbad9fb63b8d_003EUnsupportedOSPlatform("browser")]
	public bool? UseDefaultCredentials
	{
		get
		{
			ThrowIfUnsupportedPlatform();
			return _useDefaultCredentials;
		}
		set
		{
			ThrowIfUnsupportedPlatform();
			_useDefaultCredentials = value;
		}
	}

	public TransferFormat DefaultTransferFormat { get; set; } = TransferFormat.Binary;

	[_003C8d1b3afd_002D3739_002D4764_002Da95a_002Dbbad9fb63b8d_003EUnsupportedOSPlatform("browser")]
	public Action<ClientWebSocketOptions>? WebSocketConfiguration
	{
		get
		{
			ThrowIfUnsupportedPlatform();
			return _webSocketConfiguration;
		}
		set
		{
			ThrowIfUnsupportedPlatform();
			_webSocketConfiguration = value;
		}
	}

	public bool UseStatefulReconnect { get; set; }

	public HttpConnectionOptions()
	{
		_headers = new Dictionary<string, string>();
		if (!_003C8d1b3afd_002D3739_002D4764_002Da95a_002Dbbad9fb63b8d_003EOperatingSystem.IsBrowser())
		{
			_clientCertificates = new X509CertificateCollection();
		}
		_cookies = new CookieContainer();
		Transports = HttpTransports.All;
		TransportMaxBufferSize = 1048576L;
		ApplicationMaxBufferSize = 1048576L;
	}

	private static void ThrowIfUnsupportedPlatform()
	{
		if (_003C8d1b3afd_002D3739_002D4764_002Da95a_002Dbbad9fb63b8d_003EOperatingSystem.IsBrowser())
		{
			throw new PlatformNotSupportedException();
		}
	}
}
