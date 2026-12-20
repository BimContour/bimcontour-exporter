using System;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace Microsoft.Net.Http.Server;

internal class WebListenerSettings
{
	private const long DefaultRequestQueueLength = 1000L;

	private long _requestQueueLength = 1000L;

	private RequestQueue _requestQueue;

	private ILogger _logger = NullLogger.Instance;

	public ILogger Logger
	{
		get
		{
			return _logger;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			_logger = value;
		}
	}

	public UrlPrefixCollection UrlPrefixes { get; } = new UrlPrefixCollection();

	public AuthenticationManager Authentication { get; } = new AuthenticationManager();

	public TimeoutManager Timeouts { get; } = new TimeoutManager();

	public bool ThrowWriteExceptions { get; set; }

	public long RequestQueueLimit
	{
		get
		{
			return _requestQueueLength;
		}
		set
		{
			if (value <= 0)
			{
				throw new ArgumentOutOfRangeException("value", value, string.Empty);
			}
			if (_requestQueue != null)
			{
				_requestQueue.SetLengthLimit(_requestQueueLength);
			}
			_requestQueueLength = value;
		}
	}

	internal void SetRequestQueueLimit(RequestQueue requestQueue)
	{
		_requestQueue = requestQueue;
		if (_requestQueueLength != 1000)
		{
			_requestQueue.SetLengthLimit(_requestQueueLength);
		}
	}
}
