using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Primitives;

namespace Microsoft.Net.Http.Server;

internal sealed class Response
{
	private enum ResponseState
	{
		Created,
		ComputedHeaders,
		Started,
		Closed
	}

	private ResponseState _responseState;

	private string _reasonPhrase;

	private ResponseStream _nativeStream;

	private AuthenticationSchemes _authChallenges;

	private TimeSpan? _cacheTtl;

	private long _expectedBodyLength;

	private BoundaryType _boundaryType;

	private HttpApi.HTTP_RESPONSE_V2 _nativeResponse;

	private static readonly int[] StatusWithNoResponseBody = new int[5] { 100, 101, 204, 205, 304 };

	private RequestContext RequestContext { get; }

	private Request Request => RequestContext.Request;

	public int StatusCode
	{
		get
		{
			return _nativeResponse.Response_V1.StatusCode;
		}
		set
		{
			if (value <= 100 || 999 < value)
			{
				throw new ArgumentOutOfRangeException("value", value, string.Format(Resources.Exception_InvalidStatusCode, value));
			}
			CheckResponseStarted();
			_nativeResponse.Response_V1.StatusCode = (ushort)value;
		}
	}

	public string ReasonPhrase
	{
		get
		{
			return _reasonPhrase;
		}
		set
		{
			CheckResponseStarted();
			_reasonPhrase = value;
		}
	}

	public Stream Body
	{
		get
		{
			EnsureResponseStream();
			return _nativeStream;
		}
	}

	internal bool BodyIsFinished => _nativeStream?.IsDisposed ?? (_responseState >= ResponseState.Closed);

	public AuthenticationSchemes AuthenticationChallenges
	{
		get
		{
			return _authChallenges;
		}
		set
		{
			CheckResponseStarted();
			_authChallenges = value;
		}
	}

	public HeaderCollection Headers { get; }

	internal long ExpectedBodyLength => _expectedBodyLength;

	public long? ContentLength
	{
		get
		{
			string text = Headers["Content-Length"];
			if (!string.IsNullOrWhiteSpace(text))
			{
				text = text.Trim();
				if (string.Equals("0", text, StringComparison.Ordinal))
				{
					return 0L;
				}
				if (long.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture.NumberFormat, out var result))
				{
					return result;
				}
			}
			return null;
		}
		set
		{
			CheckResponseStarted();
			if (!value.HasValue)
			{
				Headers.Remove("Content-Length");
				return;
			}
			if (value.Value < 0)
			{
				throw new ArgumentOutOfRangeException("value", value.Value, "Cannot be negative.");
			}
			if (value.Value == 0L)
			{
				Headers["Content-Length"] = "0";
			}
			else
			{
				Headers["Content-Length"] = value.Value.ToString(CultureInfo.InvariantCulture);
			}
		}
	}

	public string ContentType
	{
		get
		{
			return Headers["Content-Type"];
		}
		set
		{
			CheckResponseStarted();
			if (string.IsNullOrEmpty(value))
			{
				Headers.Remove("Content-Type");
			}
			else
			{
				Headers["Content-Type"] = value;
			}
		}
	}

	public TimeSpan? CacheTtl
	{
		get
		{
			return _cacheTtl;
		}
		set
		{
			CheckResponseStarted();
			_cacheTtl = value;
		}
	}

	internal BoundaryType BoundaryType => _boundaryType;

	internal bool HasComputedHeaders => _responseState >= ResponseState.ComputedHeaders;

	public bool HasStarted => _responseState >= ResponseState.Started;

	internal Response(RequestContext requestContext)
	{
		RequestContext = requestContext;
		Headers = new HeaderCollection();
		_nativeResponse = default;
		Headers.IsReadOnly = false;
		Headers.Clear();
		_reasonPhrase = null;
		_boundaryType = BoundaryType.None;
		_nativeResponse.Response_V1.StatusCode = 200;
		_nativeResponse.Response_V1.Version.MajorVersion = 1;
		_nativeResponse.Response_V1.Version.MinorVersion = 1;
		_responseState = ResponseState.Created;
		_expectedBodyLength = 0L;
		_nativeStream = null;
		_cacheTtl = null;
		_authChallenges = RequestContext.Server.Settings.Authentication.Schemes;
	}

	private string GetReasonPhrase(int statusCode)
	{
		string text = ReasonPhrase;
		if (string.IsNullOrWhiteSpace(text))
		{
			text = HttpReasonPhrase.Get(statusCode) ?? string.Empty;
		}
		return text;
	}

	private static bool CanSendResponseBody(int responseCode)
	{
		for (int i = 0; i < StatusWithNoResponseBody.Length; i++)
		{
			if (responseCode == StatusWithNoResponseBody[i])
			{
				return false;
			}
		}
		return true;
	}

	internal void Abort()
	{
		_responseState = ResponseState.Closed;
	}

	internal void Dispose()
	{
		if (_responseState < ResponseState.Closed)
		{
			EnsureResponseStream();
			_nativeStream.Dispose();
			_responseState = ResponseState.Closed;
		}
	}

	private void CheckResponseStarted()
	{
		if (HasStarted)
		{
			throw new InvalidOperationException("Headers already sent.");
		}
	}

	private void EnsureResponseStream()
	{
		if (_nativeStream == null)
		{
			_nativeStream = new ResponseStream(RequestContext);
		}
	}

	internal unsafe uint SendHeaders(HttpApi.HTTP_DATA_CHUNK[] dataChunks, ResponseStreamAsyncResult asyncResult, HttpApi.HTTP_FLAGS flags, bool isOpaqueUpgrade)
	{
		_responseState = ResponseState.Started;
		string reasonPhrase = GetReasonPhrase(StatusCode);
		List<GCHandle> list = SerializeHeaders(isOpaqueUpgrade);
		uint num;
		try
		{
			if (dataChunks != null)
			{
				if (list == null)
				{
					list = new List<GCHandle>();
				}
				GCHandle item = GCHandle.Alloc(dataChunks, GCHandleType.Pinned);
				list.Add(item);
				_nativeResponse.Response_V1.EntityChunkCount = (ushort)dataChunks.Length;
				_nativeResponse.Response_V1.pEntityChunks = (HttpApi.HTTP_DATA_CHUNK*)(void*)item.AddrOfPinnedObject();
			}
			else if (asyncResult != null && asyncResult.DataChunks != null)
			{
				_nativeResponse.Response_V1.EntityChunkCount = asyncResult.DataChunkCount;
				_nativeResponse.Response_V1.pEntityChunks = asyncResult.DataChunks;
			}
			else
			{
				_nativeResponse.Response_V1.EntityChunkCount = 0;
				_nativeResponse.Response_V1.pEntityChunks = null;
			}
			HttpApi.HTTP_CACHE_POLICY hTTP_CACHE_POLICY = default;
			if (_cacheTtl.HasValue && _cacheTtl.Value > TimeSpan.Zero)
			{
				hTTP_CACHE_POLICY.Policy = HttpApi.HTTP_CACHE_POLICY_TYPE.HttpCachePolicyTimeToLive;
				hTTP_CACHE_POLICY.SecondsToLive = (uint)Math.Min(_cacheTtl.Value.Ticks / 10000000, 2147483647L);
			}
			byte[] bytes = HeaderEncoding.GetBytes(reasonPhrase);
			fixed (byte* pReason = bytes)
			{
				_nativeResponse.Response_V1.ReasonLength = (ushort)bytes.Length;
				_nativeResponse.Response_V1.pReason = (sbyte*)pReason;
				fixed (HttpApi.HTTP_RESPONSE_V2* nativeResponse = &_nativeResponse)
				{
					uint bytesSent = default;
					num = HttpApi.HttpSendHttpResponse(RequestContext.Server.RequestQueue.Handle, Request.RequestId, (uint)flags, nativeResponse, &hTTP_CACHE_POLICY, &bytesSent, SafeLocalFree.Zero, 0u, (asyncResult == null) ? SafeNativeOverlapped.Zero : asyncResult.NativeOverlapped, IntPtr.Zero);
					if (asyncResult != null && num == 0 && WebListener.SkipIOCPCallbackOnSuccess)
					{
						asyncResult.BytesSent = bytesSent;
					}
				}
			}
		}
		finally
		{
			FreePinnedHeaders(list);
		}
		return num;
	}

	internal HttpApi.HTTP_FLAGS ComputeHeaders(long writeCount, bool endOfRequest = false)
	{
		if (StatusCode == 401)
		{
			RequestContext.Server.Settings.Authentication.SetAuthenticationChallenge(RequestContext);
		}
		HttpApi.HTTP_FLAGS result = HttpApi.HTTP_FLAGS.NONE;
		_responseState = ResponseState.ComputedHeaders;
		Version protocolVersion = Request.ProtocolVersion;
		StringValues stringValues = Request.Headers["Connection"];
		bool isHeadMethod = Request.IsHeadMethod;
		bool flag = Matches("close", stringValues);
		StringValues stringValues2 = Headers["Connection"];
		StringValues stringValues3 = Headers["Transfer-Encoding"];
		long? contentLength = ContentLength;
		bool flag2 = Matches("close", stringValues2);
		bool flag3 = Matches("chunked", stringValues3);
		bool flag4 = CanSendResponseBody(RequestContext.Response.StatusCode);
		bool flag5 = true;
		if ((protocolVersion <= Constants.V1_0 || ((protocolVersion == Constants.V1_1) & flag)) | flag2)
		{
			flag5 = false;
		}
		if (contentLength.HasValue)
		{
			_boundaryType = BoundaryType.ContentLength;
			_expectedBodyLength = contentLength.Value;
			if (_expectedBodyLength == writeCount && !isHeadMethod)
			{
				ContentLength = null;
			}
		}
		else if (flag3)
		{
			_boundaryType = BoundaryType.PassThrough;
		}
		else if (endOfRequest && !(isHeadMethod & flag4))
		{
			if (flag4)
			{
				Headers["Content-Length"] = "0";
			}
			_boundaryType = BoundaryType.ContentLength;
			_expectedBodyLength = 0L;
		}
		else if (protocolVersion == Constants.V1_1)
		{
			_boundaryType = BoundaryType.Chunked;
			Headers["Transfer-Encoding"] = "chunked";
		}
		else
		{
			flag5 = false;
			_boundaryType = BoundaryType.Close;
		}
		if (!flag5)
		{
			if (!flag2)
			{
				Headers.Append("Connection", "close");
			}
			result = HttpApi.HTTP_FLAGS.HTTP_RECEIVE_REQUEST_FLAG_COPY_BODY;
		}
		return result;
	}

	private static bool Matches(string knownValue, string input)
	{
		return string.Equals(knownValue, input?.Trim(), StringComparison.OrdinalIgnoreCase);
	}

	private unsafe List<GCHandle> SerializeHeaders(bool isOpaqueUpgrade)
	{
		Headers.IsReadOnly = true;
		HttpApi.HTTP_UNKNOWN_HEADER[] array = null;
		HttpApi.HTTP_RESPONSE_INFO[] array2 = null;
		if (Headers.Count == 0)
		{
			return null;
		}
		byte[] array3 = null;
		List<GCHandle> list = new List<GCHandle>();
		int num = 0;
		int num2 = 0;
		foreach (KeyValuePair<string, StringValues> header in Headers)
		{
			if (header.Value.Count != 0)
			{
				int num3 = HttpApi.HTTP_RESPONSE_HEADER_ID.IndexOfKnownHeader(header.Key);
				if (num3 == -1 || (isOpaqueUpgrade && num3 == 1))
				{
					num += header.Value.Count;
				}
				else if (header.Value.Count > 1)
				{
					num2++;
				}
			}
		}
		try
		{
			fixed (HttpApi.HTTP_KNOWN_HEADER* knownHeaders = &_nativeResponse.Response_V1.Headers.KnownHeaders)
			{
				foreach (KeyValuePair<string, StringValues> header2 in Headers)
				{
					if (header2.Value.Count == 0)
					{
						continue;
					}
					string key = header2.Key;
					StringValues value = header2.Value;
					int num3 = HttpApi.HTTP_RESPONSE_HEADER_ID.IndexOfKnownHeader(key);
					GCHandle item;
					if (num3 == -1 || (isOpaqueUpgrade && num3 == 1))
					{
						if (array == null)
						{
							array = new HttpApi.HTTP_UNKNOWN_HEADER[num];
							item = GCHandle.Alloc(array, GCHandleType.Pinned);
							list.Add(item);
							_nativeResponse.Response_V1.Headers.pUnknownHeaders = (HttpApi.HTTP_UNKNOWN_HEADER*)(void*)item.AddrOfPinnedObject();
						}
						for (int i = 0; i < value.Count; i++)
						{
							array3 = HeaderEncoding.GetBytes(key);
							array[_nativeResponse.Response_V1.Headers.UnknownHeaderCount].NameLength = (ushort)array3.Length;
							item = GCHandle.Alloc(array3, GCHandleType.Pinned);
							list.Add(item);
							array[_nativeResponse.Response_V1.Headers.UnknownHeaderCount].pName = (sbyte*)(void*)item.AddrOfPinnedObject();
							array3 = HeaderEncoding.GetBytes(value[i] ?? string.Empty);
							array[_nativeResponse.Response_V1.Headers.UnknownHeaderCount].RawValueLength = (ushort)array3.Length;
							item = GCHandle.Alloc(array3, GCHandleType.Pinned);
							list.Add(item);
							array[_nativeResponse.Response_V1.Headers.UnknownHeaderCount].pRawValue = (sbyte*)(void*)item.AddrOfPinnedObject();
							_nativeResponse.Response_V1.Headers.UnknownHeaderCount++;
						}
						continue;
					}
					if (header2.Value.Count == 1)
					{
						array3 = HeaderEncoding.GetBytes(value[0] ?? string.Empty);
						knownHeaders[num3].RawValueLength = (ushort)array3.Length;
						item = GCHandle.Alloc(array3, GCHandleType.Pinned);
						list.Add(item);
						knownHeaders[num3].pRawValue = (sbyte*)(void*)item.AddrOfPinnedObject();
						continue;
					}
					if (array2 == null)
					{
						array2 = new HttpApi.HTTP_RESPONSE_INFO[num2];
						item = GCHandle.Alloc(array2, GCHandleType.Pinned);
						list.Add(item);
						_nativeResponse.pResponseInfo = (HttpApi.HTTP_RESPONSE_INFO*)(void*)item.AddrOfPinnedObject();
					}
					array2[_nativeResponse.ResponseInfoCount].Type = HttpApi.HTTP_RESPONSE_INFO_TYPE.HttpResponseInfoTypeMultipleKnownHeaders;
					array2[_nativeResponse.ResponseInfoCount].Length = (uint)Marshal.SizeOf<HttpApi.HTTP_MULTIPLE_KNOWN_HEADERS>();
					HttpApi.HTTP_MULTIPLE_KNOWN_HEADERS hTTP_MULTIPLE_KNOWN_HEADERS = new HttpApi.HTTP_MULTIPLE_KNOWN_HEADERS
					{
						HeaderId = (HttpApi.HTTP_RESPONSE_HEADER_ID.Enum)num3,
						Flags = HttpApi.HTTP_RESPONSE_INFO_FLAGS.PreserveOrder
					};
					HttpApi.HTTP_KNOWN_HEADER[] array4 = new HttpApi.HTTP_KNOWN_HEADER[value.Count];
					item = GCHandle.Alloc(array4, GCHandleType.Pinned);
					list.Add(item);
					hTTP_MULTIPLE_KNOWN_HEADERS.KnownHeaders = (HttpApi.HTTP_KNOWN_HEADER*)(void*)item.AddrOfPinnedObject();
					for (int j = 0; j < value.Count; j++)
					{
						array3 = HeaderEncoding.GetBytes(value[j] ?? string.Empty);
						array4[hTTP_MULTIPLE_KNOWN_HEADERS.KnownHeaderCount].RawValueLength = (ushort)array3.Length;
						item = GCHandle.Alloc(array3, GCHandleType.Pinned);
						list.Add(item);
						array4[hTTP_MULTIPLE_KNOWN_HEADERS.KnownHeaderCount].pRawValue = (sbyte*)(void*)item.AddrOfPinnedObject();
						hTTP_MULTIPLE_KNOWN_HEADERS.KnownHeaderCount++;
					}
					item = GCHandle.Alloc(hTTP_MULTIPLE_KNOWN_HEADERS, GCHandleType.Pinned);
					list.Add(item);
					array2[_nativeResponse.ResponseInfoCount].pInfo = (HttpApi.HTTP_MULTIPLE_KNOWN_HEADERS*)(void*)item.AddrOfPinnedObject();
					_nativeResponse.ResponseInfoCount++;
				}
				return list;
			}
		}
		catch
		{
			FreePinnedHeaders(list);
			throw;
		}
	}

	private static void FreePinnedHeaders(List<GCHandle> pinnedHeaders)
	{
		if (pinnedHeaders == null)
		{
			return;
		}
		foreach (GCHandle pinnedHeader in pinnedHeaders)
		{
			if (pinnedHeader.IsAllocated)
			{
				pinnedHeader.Free();
			}
		}
	}

	internal void SendOpaqueUpgrade()
	{
		_boundaryType = BoundaryType.Close;
		ulong num = SendHeaders(null, null, HttpApi.HTTP_FLAGS.HTTP_SEND_RESPONSE_FLAG_MORE_DATA | HttpApi.HTTP_FLAGS.HTTP_SEND_RESPONSE_FLAG_BUFFER_DATA | HttpApi.HTTP_FLAGS.HTTP_SEND_RESPONSE_FLAG_OPAQUE, isOpaqueUpgrade: true);
		if (num != 0L)
		{
			throw new WebListenerException((int)num);
		}
	}

	internal void CancelLastWrite()
	{
		_nativeStream?.CancelLastWrite();
	}

	public Task SendFileAsync(string path, long offset, long? count, CancellationToken cancel)
	{
		EnsureResponseStream();
		return _nativeStream.SendFileAsync(path, offset, count, cancel);
	}

	internal void SwitchToOpaqueMode()
	{
		EnsureResponseStream();
		_nativeStream.SwitchToOpaqueMode();
	}
}
