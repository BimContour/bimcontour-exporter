using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using NLog.Common;
using NLog.Config;
using NLog.Layouts;
using NLog.Time;

namespace NLog.Targets;

[Target("WebService")]
internal sealed class WebServiceTarget : MethodCallTargetBase
{
	private abstract class HttpPostFormatterBase
	{
		private string? _contentType;

		protected string ContentType => _contentType ?? (_contentType = GetContentType(Target));

		protected WebServiceTarget Target { get; }

		protected HttpPostFormatterBase(WebServiceTarget target)
		{
			Target = target;
		}

		protected virtual string GetContentType(WebServiceTarget target)
		{
			return "charset=" + target.Encoding.WebName;
		}

		public void PrepareRequest(HttpRequestMessage request, object?[] parameterValues)
		{
			string value = InitRequest(request);
			MemoryStream memoryStream = new MemoryStream();
			WriteContent(memoryStream, parameterValues);
			WriteStreamAndFixPreamble(memoryStream, Target.IncludeBOM, Target.Encoding);
			if (memoryStream.Length > 0)
			{
				ByteArrayContent byteArrayContent = new ByteArrayContent(memoryStream.GetBuffer(), 0, (int)memoryStream.Length);
				byteArrayContent.Headers.TryAddWithoutValidation("Content-Type", value);
				request.Content = byteArrayContent;
			}
			memoryStream.Dispose();
		}

		protected virtual string InitRequest(HttpRequestMessage request)
		{
			return ContentType;
		}

		protected abstract void WriteContent(MemoryStream ms, object?[] parameterValues);
	}

	private sealed class HttpPostFormEncodedFormatter : HttpPostTextFormatterBase
	{
		public HttpPostFormEncodedFormatter(WebServiceTarget target)
			: base(target)
		{
		}

		protected override string GetContentType(WebServiceTarget target)
		{
			return "application/x-www-form-urlencoded" + "; " + base.GetContentType(target);
		}

		protected override void WriteStringContent(StringBuilder builder, object?[] parameterValues)
		{
			Target.BuildWebServiceQueryParameters(parameterValues, builder);
		}
	}

	private sealed class HttpPostJsonFormatter : HttpPostTextFormatterBase
	{
		private readonly IJsonConverter _jsonConverter;

		public HttpPostJsonFormatter(WebServiceTarget target)
			: base(target)
		{
			_jsonConverter = target.ResolveService<IJsonConverter>();
		}

		protected override string GetContentType(WebServiceTarget target)
		{
			return "application/json" + "; " + base.GetContentType(target);
		}

		protected override void WriteStringContent(StringBuilder builder, object?[] parameterValues)
		{
			if (Target.Parameters.Count == 1 && string.IsNullOrEmpty(Target.Parameters[0].Name) && parameterValues[0] is string value)
			{
				builder.Append(value);
				return;
			}
			builder.Append('{');
			string value2 = string.Empty;
			for (int i = 0; i < Target.Parameters.Count; i++)
			{
				MethodCallParameter methodCallParameter = Target.Parameters[i];
				builder.Append(value2);
				builder.Append('"');
				builder.Append(methodCallParameter.Name);
				builder.Append("\":");
				_jsonConverter.SerializeObject(parameterValues[i], builder);
				value2 = ",";
			}
			builder.Append('}');
		}
	}

	private sealed class HttpPostSoap11Formatter : HttpPostSoapFormatterBase
	{
		private readonly string _defaultSoapAction;

		protected override string SoapEnvelopeNamespace => "http://schemas.xmlsoap.org/soap/envelope/";

		protected override string SoapName => "soap";

		public HttpPostSoap11Formatter(WebServiceTarget target)
			: base(target)
		{
			_defaultSoapAction = HttpPostSoapFormatterBase.GetDefaultSoapAction(target);
		}

		protected override string GetContentType(WebServiceTarget target)
		{
			return "text/xml" + "; " + base.GetContentType(target);
		}

		protected override string InitRequest(HttpRequestMessage request)
		{
			string result = base.InitRequest(request);
			IList<MethodCallParameter> headers = Target.Headers;
			if ((headers != null && headers.Count == 0) || !request.Headers.Contains("SOAPAction"))
			{
				request.Headers.TryAddWithoutValidation("SOAPAction", _defaultSoapAction);
			}
			return result;
		}
	}

	private sealed class HttpPostSoap12Formatter : HttpPostSoapFormatterBase
	{
		protected override string SoapEnvelopeNamespace => "http://www.w3.org/2003/05/soap-envelope";

		protected override string SoapName => "soap12";

		public HttpPostSoap12Formatter(WebServiceTarget target)
			: base(target)
		{
		}

		protected override string GetContentType(WebServiceTarget target)
		{
			return GetContentTypeSoap12(target, HttpPostSoapFormatterBase.GetDefaultSoapAction(target));
		}

		protected override string InitRequest(HttpRequestMessage request)
		{
			string result = base.InitRequest(request);
			IList<MethodCallParameter> headers = Target.Headers;
			if (headers != null && headers.Count > 0 && request.Headers.TryGetValues("SOAPAction", out var values) && values != null)
			{
				string text = values.FirstOrDefault() ?? string.Empty;
				if (!string.IsNullOrEmpty(text))
				{
					return GetContentTypeSoap12(Target, text);
				}
			}
			return result;
		}

		private string GetContentTypeSoap12(WebServiceTarget target, string soapAction)
		{
			return "application/soap+xml" + "; " + base.GetContentType(target) + "; action=\"" + soapAction + "\"";
		}
	}

	private abstract class HttpPostSoapFormatterBase : HttpPostXmlFormatterBase
	{
		private readonly XmlWriterSettings _xmlWriterSettings;

		protected abstract string SoapEnvelopeNamespace { get; }

		protected abstract string SoapName { get; }

		protected HttpPostSoapFormatterBase(WebServiceTarget target)
			: base(target)
		{
			_xmlWriterSettings = new XmlWriterSettings
			{
				Encoding = target.Encoding
			};
		}

		protected override void WriteContent(MemoryStream ms, object?[] parameterValues)
		{
			using XmlWriter xmlWriter = XmlWriter.Create(ms, _xmlWriterSettings);
			xmlWriter.WriteStartElement(SoapName, "Envelope", SoapEnvelopeNamespace);
			xmlWriter.WriteStartElement("Body", SoapEnvelopeNamespace);
			xmlWriter.WriteStartElement(Target.MethodName, Target.Namespace);
			WriteAllParametersToCurrentElement(xmlWriter, parameterValues);
			xmlWriter.WriteEndElement();
			xmlWriter.WriteEndElement();
			xmlWriter.WriteEndElement();
			xmlWriter.Flush();
		}

		protected static string GetDefaultSoapAction(WebServiceTarget target)
		{
			if (!target.Namespace.EndsWith("/", StringComparison.Ordinal))
			{
				return target.Namespace + "/" + target.MethodName;
			}
			return target.Namespace + target.MethodName;
		}
	}

	private abstract class HttpPostTextFormatterBase : HttpPostFormatterBase
	{
		private readonly StringBuilder _reusableStringBuilder = new StringBuilder();

		private readonly char[] _reusableEncodingBuffer = new char[1024];

		private readonly byte[] _encodingPreamble;

		protected HttpPostTextFormatterBase(WebServiceTarget target)
			: base(target)
		{
			_encodingPreamble = target.Encoding.GetPreamble();
		}

		protected override void WriteContent(MemoryStream ms, object?[] parameterValues)
		{
			lock (_reusableStringBuilder)
			{
				try
				{
					_reusableStringBuilder.Length = 0;
					WriteStringContent(_reusableStringBuilder, parameterValues);
					if (_encodingPreamble.Length != 0)
					{
						ms.Write(_encodingPreamble, 0, _encodingPreamble.Length);
					}
					int maxByteCount = Target.Encoding.GetMaxByteCount(_reusableStringBuilder.Length);
					ms.SetLength(ms.Position + maxByteCount);
					for (int i = 0; i < _reusableStringBuilder.Length; i += _reusableEncodingBuffer.Length)
					{
						int num = Math.Min(_reusableStringBuilder.Length - i, _reusableEncodingBuffer.Length);
						_reusableStringBuilder.CopyTo(i, _reusableEncodingBuffer, 0, num);
						maxByteCount = Target.Encoding.GetBytes(_reusableEncodingBuffer, 0, num, ms.GetBuffer(), (int)ms.Position);
						ms.Position += maxByteCount;
					}
					if (ms.Position != ms.Length)
					{
						ms.SetLength(ms.Position);
					}
				}
				finally
				{
					_reusableStringBuilder.Length = 0;
				}
			}
		}

		protected abstract void WriteStringContent(StringBuilder builder, object?[] parameterValues);
	}

	private sealed class HttpPostXmlDocumentFormatter : HttpPostXmlFormatterBase
	{
		private readonly XmlWriterSettings _xmlWriterSettings;

		public HttpPostXmlDocumentFormatter(WebServiceTarget target)
			: base(target)
		{
			if (string.IsNullOrEmpty(target.XmlRoot))
			{
				throw new InvalidOperationException("WebServiceProtocol.Xml requires WebServiceTarget.XmlRoot to be set.");
			}
			_xmlWriterSettings = new XmlWriterSettings
			{
				Encoding = target.Encoding,
				OmitXmlDeclaration = true,
				Indent = false
			};
		}

		protected override string GetContentType(WebServiceTarget target)
		{
			return "application/xml" + "; " + base.GetContentType(target);
		}

		protected override void WriteContent(MemoryStream ms, object?[] parameterValues)
		{
			using XmlWriter xmlWriter = XmlWriter.Create(ms, _xmlWriterSettings);
			xmlWriter.WriteStartElement(Target.XmlRoot, Target.XmlRootNamespace);
			WriteAllParametersToCurrentElement(xmlWriter, parameterValues);
			xmlWriter.WriteEndElement();
			xmlWriter.Flush();
		}
	}

	private abstract class HttpPostXmlFormatterBase : HttpPostFormatterBase
	{
		protected HttpPostXmlFormatterBase(WebServiceTarget target)
			: base(target)
		{
		}

		protected void WriteAllParametersToCurrentElement(XmlWriter currentXmlWriter, object?[] parameterValues)
		{
			for (int i = 0; i < Target.Parameters.Count; i++)
			{
				currentXmlWriter.WriteStartElement(Target.Parameters[i].Name);
				currentXmlWriter.WriteValue(parameterValues[i] ?? string.Empty);
				currentXmlWriter.WriteEndElement();
			}
		}
	}

	private const string SoapEnvelopeNamespaceUri = "http://schemas.xmlsoap.org/soap/envelope/";

	private const string Soap12EnvelopeNamespaceUri = "http://www.w3.org/2003/05/soap-envelope";

	private static readonly Dictionary<WebServiceProtocol, Func<WebServiceTarget, HttpPostFormatterBase>> _postFormatterFactories = new Dictionary<WebServiceProtocol, Func<WebServiceTarget, HttpPostFormatterBase>>
	{
		{
			WebServiceProtocol.Soap11,
			(WebServiceTarget t) => new HttpPostSoap11Formatter(t)
		},
		{
			WebServiceProtocol.Soap12,
			(WebServiceTarget t) => new HttpPostSoap12Formatter(t)
		},
		{
			WebServiceProtocol.HttpPost,
			(WebServiceTarget t) => new HttpPostFormEncodedFormatter(t)
		},
		{
			WebServiceProtocol.JsonPost,
			(WebServiceTarget t) => new HttpPostJsonFormatter(t)
		},
		{
			WebServiceProtocol.XmlPost,
			(WebServiceTarget t) => new HttpPostXmlDocumentFormatter(t)
		}
	};

	private KeyValuePair<WebServiceProtocol, HttpPostFormatterBase?> _activeProtocol = new KeyValuePair<WebServiceProtocol, HttpPostFormatterBase>(WebServiceProtocol.Soap11, null);

	private IJsonConverter? _jsonConverter;

	private HttpClient? _httpClient;

	private DateTime _httpClientExpiry;

	private long _pendingWriteOperations;

	private Action? _pendingFlushOperation;

	public Layout<Uri> Url { get; set; } = new Layout<Uri>((Uri?)null);

	public Layout? UserAgent { get; set; }

	public string MethodName { get; set; } = string.Empty;

	public string Namespace { get; set; } = string.Empty;

	public WebServiceProtocol Protocol
	{
		get
		{
			return _activeProtocol.Key;
		}
		set
		{
			_activeProtocol = new KeyValuePair<WebServiceProtocol, HttpPostFormatterBase>(value, null);
		}
	}

	public WebServiceProxyType ProxyType { get; set; }

	public Layout? ProxyAddress { get; set; }

	public bool? IncludeBOM { get; set; }

	public Encoding Encoding { get; set; }

	[Obsolete("Replaced by WebUtility.UrlEncode. Marked obsolete with NLog 6.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public bool EscapeDataRfc3986 { get; set; }

	[Obsolete("Replaced by WebUtility.UrlEncode. Marked obsolete with NLog 6.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public bool EscapeDataNLogLegacy { get; set; }

	public string XmlRoot { get; set; } = string.Empty;

	public string XmlRootNamespace { get; set; } = string.Empty;

	[ArrayParameter(typeof(MethodCallParameter), "header")]
	public IList<MethodCallParameter> Headers { get; } = new List<MethodCallParameter>();

	public bool PreAuthenticate { get; set; }

	public bool? Expect100Continue { get; set; }

	private IJsonConverter JsonConverter => _jsonConverter ?? (_jsonConverter = ResolveService<IJsonConverter>());

	public WebServiceTarget()
	{
		Protocol = WebServiceProtocol.Soap11;
		Encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
		IncludeBOM = false;
	}

	public WebServiceTarget(string name)
		: this()
	{
		Name = name;
	}

	internal void SetHttpClient(HttpClient? httpClient)
	{
		_httpClient = httpClient;
		_httpClientExpiry = ((httpClient != null) ? DateTime.MaxValue : DateTime.MinValue);
	}

	protected override void DoInvoke(object?[] parameters)
	{
		throw new NotSupportedException();
	}

	protected override void DoInvoke(object?[] parameters, AsyncLogEventInfo logEvent)
	{
		Uri url = null;
		AsyncContinuation continuation = logEvent.Continuation;
		HttpRequestMessage request;
		try
		{
			url = BuildWebServiceUrl(logEvent.LogEvent, parameters);
			if ((object)url == null)
			{
				InternalLogger.Error("{0}: Error creating request with invalid url={1}", this, Url);
				continuation(new ArgumentException("Invalid Url for HttpClient"));
				return;
			}
			request = CreateHttpRequest(parameters, logEvent.LogEvent, url);
		}
		catch (Exception ex)
		{
			InternalLogger.Error(ex, "{0}: Error creating request for url={1}", this, url);
			continuation(ex);
			throw;
		}
		HttpClient httpClient = ResolveHttpClient(logEvent.LogEvent);
		HttpStatusCode httpStatusCode = (HttpStatusCode)0;
		Interlocked.Increment(ref _pendingWriteOperations);
		try
		{
			httpClient.SendAsync(request).ContinueWith((Task<HttpResponseMessage> task) =>
			{
				request.Dispose();
				if (task.IsFaulted)
				{
					Exception ex3 = task.Exception?.InnerException ?? task.Exception;
					InternalLogger.Error(ex3, "{0}: Error receiving response for url={1}", this, url);
					DoInvokeCompleted(continuation, ex3);
					return;
				}
				try
				{
					using (HttpResponseMessage httpResponseMessage = task.Result)
					{
						httpStatusCode = httpResponseMessage.StatusCode;
						httpResponseMessage.EnsureSuccessStatusCode();
					}
					DoInvokeCompleted(continuation, null);
				}
				catch (Exception ex4)
				{
					InternalLogger.Error(ex4, "{0}: Error receiving response for url={1}", this, url);
					DoInvokeCompleted(continuation, ex4);
				}
			}, CancellationToken.None, TaskContinuationOptions.DenyChildAttach, TaskScheduler.Default);
		}
		catch (Exception ex2)
		{
			InternalLogger.Error(ex2, "{0}: Error starting request for url={1}", this, url);
			request.Dispose();
			if (httpStatusCode == 0 && TimeSource.Current.Time - _httpClientExpiry > TimeSpan.FromSeconds(5.0))
			{
				_httpClientExpiry = DateTime.MinValue;
			}
			DoInvokeCompleted(continuation, ex2);
			if (LogManager.ThrowExceptions)
			{
				throw;
			}
		}
	}

	private HttpClient ResolveHttpClient(LogEventInfo logEvent)
	{
		HttpClient httpClient = _httpClient;
		if (httpClient != null && _httpClientExpiry > logEvent.TimeStamp)
		{
			return httpClient;
		}
		HttpClient? httpClient2 = _httpClient;
		_httpClient = null;
		httpClient2?.Dispose();
		_httpClientExpiry = logEvent.TimeStamp.AddMinutes(5.0);
		return _httpClient = CreateHttpClient();
	}

	private HttpClient CreateHttpClient()
	{
		HttpClientHandler httpClientHandler = new HttpClientHandler();
		switch (ProxyType)
		{
		case WebServiceProxyType.AutoProxy:
		{
			IWebProxy systemWebProxy = WebRequest.GetSystemWebProxy();
			systemWebProxy.Credentials = CredentialCache.DefaultCredentials;
			httpClientHandler.Proxy = systemWebProxy;
			httpClientHandler.UseProxy = true;
			break;
		}
		case WebServiceProxyType.ProxyAddress:
			if (ProxyAddress != null)
			{
				httpClientHandler.Proxy = new WebProxy(RenderLogEvent(ProxyAddress, LogEventInfo.CreateNullEvent()), BypassOnLocal: true);
				httpClientHandler.UseProxy = true;
			}
			break;
		default:
			httpClientHandler.UseProxy = false;
			break;
		case WebServiceProxyType.DefaultWebProxy:
			break;
		}
		if (PreAuthenticate || ProxyType == WebServiceProxyType.AutoProxy)
		{
			httpClientHandler.PreAuthenticate = true;
		}
		return new HttpClient(httpClientHandler);
	}

	private HttpRequestMessage CreateHttpRequest(object?[] parameters, LogEventInfo logEvent, Uri? url)
	{
		HttpRequestMessage httpRequestMessage = new HttpRequestMessage((Protocol == WebServiceProtocol.HttpGet) ? HttpMethod.Get : HttpMethod.Post, url);
		if (Expect100Continue.HasValue)
		{
			httpRequestMessage.Headers.ExpectContinue = Expect100Continue.Value;
		}
		IList<MethodCallParameter> headers = Headers;
		if (headers != null && headers.Count > 0)
		{
			for (int i = 0; i < Headers.Count; i++)
			{
				string text = RenderLogEvent(Headers[i].Layout, logEvent);
				if (text != null)
				{
					httpRequestMessage.Headers.TryAddWithoutValidation(Headers[i].Name, text);
				}
			}
		}
		string value = RenderLogEvent(UserAgent, logEvent);
		if (!string.IsNullOrEmpty(value))
		{
			httpRequestMessage.Headers.TryAddWithoutValidation("User-Agent", value);
		}
		if (Protocol != WebServiceProtocol.HttpGet)
		{
			HttpPostFormatterBase httpPostFormatterBase = _activeProtocol.Value;
			if (httpPostFormatterBase == null)
			{
				httpPostFormatterBase = _postFormatterFactories[Protocol](this);
				_activeProtocol = new KeyValuePair<WebServiceProtocol, HttpPostFormatterBase>(Protocol, httpPostFormatterBase);
			}
			httpPostFormatterBase.PrepareRequest(httpRequestMessage, parameters);
		}
		return httpRequestMessage;
	}

	private void DoInvokeCompleted(AsyncContinuation continuation, Exception? ex)
	{
		Interlocked.Decrement(ref _pendingWriteOperations);
		_pendingFlushOperation?.Invoke();
		continuation(ex);
	}

	protected override void InitializeTarget()
	{
		base.InitializeTarget();
		if ((object)Url == null || (Url.IsFixed && (object)Url.FixedValue == null))
		{
			throw new NLogConfigurationException("WebServiceTarget Url-property must be assigned. HttpClient requires Url-address.");
		}
		if (IncludeBOM.HasValue && Encoding is UTF8Encoding)
		{
			bool flag = Encoding.GetPreamble().Length != 0;
			if (IncludeBOM.Value != flag)
			{
				Encoding = new UTF8Encoding(IncludeBOM.Value);
			}
		}
	}

	protected override void FlushAsync(AsyncContinuation asyncContinuation)
	{
		long pendingWriteOperations = Interlocked.Read(ref _pendingWriteOperations);
		if (pendingWriteOperations <= 0)
		{
			asyncContinuation?.Invoke(null);
			return;
		}
		Action pendingFlushOperation = _pendingFlushOperation;
		Action newPendingFlushOperation = null;
		newPendingFlushOperation = () =>
		{
			pendingFlushOperation?.Invoke();
			if (Interlocked.Decrement(ref pendingWriteOperations) == 0L)
			{
				Interlocked.CompareExchange(ref _pendingFlushOperation, null, newPendingFlushOperation);
				asyncContinuation(null);
			}
		};
		_pendingFlushOperation = newPendingFlushOperation;
	}

	protected override void CloseTarget()
	{
		_pendingFlushOperation = null;
		_pendingWriteOperations = 0L;
		_httpClient?.Dispose();
		_httpClient = null;
		_httpClientExpiry = DateTime.MinValue;
		base.CloseTarget();
	}

	private Uri? BuildWebServiceUrl(LogEventInfo logEvent, object?[] parameterValues)
	{
		Uri uri = RenderLogEvent(Url, logEvent);
		if ((object)uri == null || Protocol != WebServiceProtocol.HttpGet)
		{
			return uri;
		}
		StringBuilder stringBuilder = new StringBuilder();
		BuildWebServiceQueryParameters(parameterValues, stringBuilder);
		string text = stringBuilder.ToString();
		UriBuilder uriBuilder = new UriBuilder(uri);
		string query = uriBuilder.Query;
		if (query != null && query.Length > 1)
		{
			uriBuilder.Query = uriBuilder.Query.Substring(1) + "&" + text;
		}
		else
		{
			uriBuilder.Query = text;
		}
		return uriBuilder.Uri;
	}

	private void BuildWebServiceQueryParameters(object?[] parameterValues, StringBuilder sb)
	{
		string value = string.Empty;
		for (int i = 0; i < Parameters.Count; i++)
		{
			sb.Append(value);
			sb.Append(Parameters[i].Name);
			sb.Append('=');
			AppendParameterAsString(parameterValues[i], sb);
			value = "&";
		}
	}

	private void AppendParameterAsString(object? parameterValue, StringBuilder sb)
	{
		if (parameterValue is IConvertible convertible)
		{
			switch (convertible.GetTypeCode())
			{
			case TypeCode.DateTime:
				sb.Append(XmlConvert.ToString(convertible.ToDateTime(CultureInfo.InvariantCulture), XmlDateTimeSerializationMode.RoundtripKind));
				return;
			default:
				JsonConverter.SerializeObject(parameterValue, sb);
				return;
			case TypeCode.Object:
			case TypeCode.Char:
			case TypeCode.String:
				break;
			}
		}
		string value = Convert.ToString(parameterValue, CultureInfo.InvariantCulture);
		sb.Append(WebUtility.UrlEncode(value));
	}

	private static void WriteStreamAndFixPreamble(MemoryStream payload, bool? writeUtf8BOM, Encoding encoding)
	{
		if (writeUtf8BOM.HasValue && encoding is UTF8Encoding)
		{
			bool flag = encoding.GetPreamble().Length == 3;
			if (!((writeUtf8BOM == true) & flag) && (writeUtf8BOM == true || flag))
			{
				byte[] buffer = payload.GetBuffer();
				int num = (int)payload.Length - 3;
				Buffer.BlockCopy(buffer, 3, buffer, 0, num);
				payload.SetLength(num);
			}
		}
	}
}
