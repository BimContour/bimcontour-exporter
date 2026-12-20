using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Claims;
using System.Security.Principal;
using System.Threading;
using Microsoft.Extensions.Primitives;

namespace Microsoft.Net.Http.Server;

internal class NativeRequestContext : IDisposable
{
	private const int DefaultBufferSize = 4096;

	private const int AlignmentPadding = 8;

	private unsafe HttpApi.HTTP_REQUEST* _nativeRequest;

	private IntPtr _originalBufferAddress;

	private byte[] _backingBuffer;

	private int _bufferAlignment;

	private SafeNativeOverlapped _nativeOverlapped;

	private AsyncAcceptContext _acceptResult;

	internal SafeNativeOverlapped NativeOverlapped => _nativeOverlapped;

	internal unsafe HttpApi.HTTP_REQUEST* NativeRequest => _nativeRequest;

	private unsafe HttpApi.HTTP_REQUEST_V2* NativeRequestV2 => (HttpApi.HTTP_REQUEST_V2*)_nativeRequest;

	internal unsafe ulong RequestId
	{
		get
		{
			return NativeRequest->RequestId;
		}
		set
		{
			NativeRequest->RequestId = value;
		}
	}

	internal unsafe ulong ConnectionId => NativeRequest->ConnectionId;

	internal unsafe HttpApi.HTTP_VERB VerbId => NativeRequest->Verb;

	internal unsafe ulong UrlContext => NativeRequest->UrlContext;

	internal unsafe ushort UnknownHeaderCount => NativeRequest->Headers.UnknownHeaderCount;

	internal unsafe SslStatus SslStatus
	{
		get
		{
			if (NativeRequest->pSslInfo != null)
			{
				if (NativeRequest->pSslInfo->SslClientCertNegotiated != 0)
				{
					return SslStatus.ClientCert;
				}
				return SslStatus.NoClientCert;
			}
			return SslStatus.Insecure;
		}
	}

	internal uint Size => (uint)(_backingBuffer.Length - 8);

	internal NativeRequestContext(AsyncAcceptContext result)
	{
		_acceptResult = result;
		AllocateNativeRequest();
	}

	internal unsafe void ReleasePins()
	{
		_originalBufferAddress = (IntPtr)_nativeRequest;
		_nativeRequest = null;
		_nativeOverlapped?.Dispose();
		_nativeOverlapped = null;
	}

	public void Dispose()
	{
		_nativeOverlapped?.Dispose();
	}

	private void SetBuffer(int size)
	{
		_backingBuffer = new byte[size + 8];
	}

	private unsafe void AllocateNativeRequest(uint? size = null)
	{
		_nativeOverlapped?.Dispose();
		uint num;
		if (size.HasValue)
		{
			num = size.Value;
		}
		else
		{
			num = ((_backingBuffer == null) ? 4096u : Size);
		}
		SetBuffer(checked((int)num));
		ThreadPoolBoundHandle boundHandle = _acceptResult.Server.RequestQueue.BoundHandle;
		_nativeOverlapped = new SafeNativeOverlapped(boundHandle, boundHandle.AllocateNativeOverlapped(AsyncAcceptContext.IOCallback, _acceptResult, _backingBuffer));
		IntPtr intPtr = Marshal.UnsafeAddrOfPinnedArrayElement(_backingBuffer, 0);
		_bufferAlignment = 0;
		_nativeRequest = (HttpApi.HTTP_REQUEST*)(void*)(intPtr + _bufferAlignment);
	}

	internal void Reset(ulong requestId = 0uL, uint? size = null)
	{
		AllocateNativeRequest(size);
		RequestId = requestId;
	}

	internal unsafe string GetVerb()
	{
		HttpApi.HTTP_VERB verb = NativeRequest->Verb;
		if (verb > HttpApi.HTTP_VERB.HttpVerbUnknown && verb < HttpApi.HTTP_VERB.HttpVerbMaximum)
		{
			return HttpApi.HttpVerbs[(int)verb];
		}
		if (verb == HttpApi.HTTP_VERB.HttpVerbUnknown && NativeRequest->pUnknownVerb != null)
		{
			return HeaderEncoding.GetString(NativeRequest->pUnknownVerb, NativeRequest->UnknownVerbLength);
		}
		return null;
	}

	internal unsafe string GetRawUrl()
	{
		if (NativeRequest->pRawUrl != null && NativeRequest->RawUrlLength > 0)
		{
			return Marshal.PtrToStringAnsi((IntPtr)NativeRequest->pRawUrl, NativeRequest->RawUrlLength);
		}
		return null;
	}

	internal unsafe byte[] GetRawUrlInBytes()
	{
		if (NativeRequest->pRawUrl != null && NativeRequest->RawUrlLength > 0)
		{
			byte[] array = new byte[NativeRequest->RawUrlLength];
			Marshal.Copy((IntPtr)NativeRequest->pRawUrl, array, 0, NativeRequest->RawUrlLength);
			return array;
		}
		return null;
	}

	internal unsafe CookedUrl GetCookedUrl()
	{
		return new CookedUrl(NativeRequest->CookedUrl);
	}

	internal unsafe Version GetVersion()
	{
		ushort majorVersion = NativeRequest->Version.MajorVersion;
		ushort minorVersion = NativeRequest->Version.MinorVersion;
		if (majorVersion == 1 && minorVersion == 1)
		{
			return Constants.V1_1;
		}
		if (majorVersion == 1 && minorVersion == 0)
		{
			return Constants.V1_0;
		}
		return new Version(majorVersion, minorVersion);
	}

	internal unsafe bool CheckAuthenticated()
	{
		HttpApi.HTTP_REQUEST_INFO* pRequestInfo = NativeRequestV2->pRequestInfo;
		ushort requestInfoCount = NativeRequestV2->RequestInfoCount;
		for (int i = 0; i < requestInfoCount; i++)
		{
			HttpApi.HTTP_REQUEST_INFO* ptr = pRequestInfo + i;
			if (ptr != null && ptr->InfoType == HttpApi.HTTP_REQUEST_INFO_TYPE.HttpRequestInfoTypeAuth && ptr->pInfo->AuthStatus == HttpApi.HTTP_AUTH_STATUS.HttpAuthStatusSuccess)
			{
				return true;
			}
		}
		return false;
	}

	internal unsafe ClaimsPrincipal GetUser()
	{
		HttpApi.HTTP_REQUEST_INFO* pRequestInfo = NativeRequestV2->pRequestInfo;
		ushort requestInfoCount = NativeRequestV2->RequestInfoCount;
		for (int i = 0; i < requestInfoCount; i++)
		{
			HttpApi.HTTP_REQUEST_INFO* ptr = pRequestInfo + i;
			if (ptr != null && ptr->InfoType == HttpApi.HTTP_REQUEST_INFO_TYPE.HttpRequestInfoTypeAuth && ptr->pInfo->AuthStatus == HttpApi.HTTP_AUTH_STATUS.HttpAuthStatusSuccess)
			{
				WindowsIdentity ntIdentity = new WindowsIdentity(ptr->pInfo->AccessToken, GetAuthTypeFromRequest(ptr->pInfo->AuthType).ToString());
				UnsafeNclNativeMethods.SafeNetHandles.CloseHandle(ptr->pInfo->AccessToken);
				return new WindowsPrincipal(ntIdentity);
			}
		}
		return new ClaimsPrincipal(new ClaimsIdentity());
	}

	private static AuthenticationSchemes GetAuthTypeFromRequest(HttpApi.HTTP_REQUEST_AUTH_TYPE input)
	{
		return input switch
		{
			HttpApi.HTTP_REQUEST_AUTH_TYPE.HttpRequestAuthTypeBasic => AuthenticationSchemes.Basic, 
			HttpApi.HTTP_REQUEST_AUTH_TYPE.HttpRequestAuthTypeNTLM => AuthenticationSchemes.NTLM, 
			HttpApi.HTTP_REQUEST_AUTH_TYPE.HttpRequestAuthTypeNegotiate => AuthenticationSchemes.Negotiate, 
			HttpApi.HTTP_REQUEST_AUTH_TYPE.HttpRequestAuthTypeKerberos => AuthenticationSchemes.Kerberos, 
			_ => throw new NotImplementedException(input.ToString()), 
		};
	}

	internal unsafe string GetKnownHeader(HttpSysRequestHeader header)
	{
		fixed (byte* backingBuffer = _backingBuffer)
		{
			HttpApi.HTTP_REQUEST* ptr = (HttpApi.HTTP_REQUEST*)(backingBuffer + _bufferAlignment);
			long num = backingBuffer - (byte*)(void*)_originalBufferAddress;
			string result = null;
			HttpApi.HTTP_KNOWN_HEADER* ptr2 = &ptr->Headers.KnownHeaders + (int)header;
			if (ptr2->pRawValue != null)
			{
				result = HeaderEncoding.GetString(ptr2->pRawValue + num, ptr2->RawValueLength);
			}
			return result;
		}
	}

	internal unsafe void GetUnknownHeaders(IDictionary<string, StringValues> unknownHeaders)
	{
		fixed (byte* backingBuffer = _backingBuffer)
		{
			HttpApi.HTTP_REQUEST* ptr = (HttpApi.HTTP_REQUEST*)(backingBuffer + _bufferAlignment);
			long num = backingBuffer - (byte*)(void*)_originalBufferAddress;
			if (ptr->Headers.UnknownHeaderCount == 0)
			{
				return;
			}
			HttpApi.HTTP_UNKNOWN_HEADER* ptr2 = (HttpApi.HTTP_UNKNOWN_HEADER*)(num + (byte*)ptr->Headers.pUnknownHeaders);
			for (int i = 0; i < ptr->Headers.UnknownHeaderCount; i++)
			{
				if (ptr2->pName != null && ptr2->NameLength > 0)
				{
					string key = HeaderEncoding.GetString(ptr2->pName + num, ptr2->NameLength);
					string text = ((ptr2->pRawValue == null || ptr2->RawValueLength <= 0) ? string.Empty : HeaderEncoding.GetString(ptr2->pRawValue + num, ptr2->RawValueLength));
					unknownHeaders[key] = text;
				}
				ptr2++;
			}
		}
	}

	internal SocketAddress GetRemoteEndPoint()
	{
		return GetEndPoint(localEndpoint: false);
	}

	internal SocketAddress GetLocalEndPoint()
	{
		return GetEndPoint(localEndpoint: true);
	}

	private unsafe SocketAddress GetEndPoint(bool localEndpoint)
	{
		fixed (byte* backingBuffer = _backingBuffer)
		{
			HttpApi.HTTP_REQUEST* ptr = (HttpApi.HTTP_REQUEST*)(backingBuffer + _bufferAlignment);
			byte* ptr2 = (byte*)(localEndpoint ? ptr->Address.pLocalAddress : ptr->Address.pRemoteAddress);
			if (ptr2 == null)
			{
				return null;
			}
			return CopyOutAddress((IntPtr)(backingBuffer + _bufferAlignment - (byte*)(void*)_originalBufferAddress + ptr2));
		}
	}

	private unsafe static SocketAddress CopyOutAddress(IntPtr address)
	{
		switch (*(ushort*)(void*)address)
		{
		case 2:
		{
			SocketAddress socketAddress2 = new SocketAddress(AddressFamily.InterNetwork, 16);
			fixed (byte* buffer2 = socketAddress2.Buffer)
			{
				for (int j = 2; j < 16; j++)
				{
					buffer2[j] = ((byte*)(void*)address)[j];
				}
			}
			return socketAddress2;
		}
		case 23:
		{
			SocketAddress socketAddress = new SocketAddress(AddressFamily.InterNetworkV6, 28);
			fixed (byte* buffer = socketAddress.Buffer)
			{
				for (int i = 2; i < 28; i++)
				{
					buffer[i] = ((byte*)(void*)address)[i];
				}
			}
			return socketAddress;
		}
		default:
			return null;
		}
	}

	internal unsafe uint GetChunks(ref int dataChunkIndex, ref uint dataChunkOffset, byte[] buffer, int offset, int size)
	{
		uint num = 0u;
		fixed (byte* backingBuffer = _backingBuffer)
		{
			HttpApi.HTTP_REQUEST* ptr = (HttpApi.HTTP_REQUEST*)(backingBuffer + _bufferAlignment);
			long num2 = backingBuffer - (byte*)(void*)_originalBufferAddress;
			if (ptr->EntityChunkCount > 0 && dataChunkIndex < ptr->EntityChunkCount && dataChunkIndex != -1)
			{
				HttpApi.HTTP_DATA_CHUNK* ptr2 = (HttpApi.HTTP_DATA_CHUNK*)(num2 + (byte*)(ptr->pEntityChunks + dataChunkIndex));
				fixed (byte* ptr3 = buffer)
				{
					byte* ptr4 = ptr3 + offset;
					while (dataChunkIndex < ptr->EntityChunkCount && num < size)
					{
						if (dataChunkOffset >= ptr2->fromMemory.BufferLength)
						{
							dataChunkOffset = 0u;
							dataChunkIndex++;
							ptr2++;
							continue;
						}
						byte* ptr5 = (byte*)(void*)ptr2->fromMemory.pBuffer + dataChunkOffset + num2;
						uint num3 = ptr2->fromMemory.BufferLength - dataChunkOffset;
						if (num3 > (uint)size)
						{
							num3 = (uint)size;
						}
						for (uint num4 = 0u; num4 < num3; num4++)
						{
							*(ptr4++) = *(ptr5++);
						}
						num += num3;
						dataChunkOffset += num3;
					}
				}
			}
			if (dataChunkIndex == ptr->EntityChunkCount)
			{
				dataChunkIndex = -1;
			}
		}
		return num;
	}
}
