using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Microsoft.Extensions.Primitives;

namespace Microsoft.Net.Http.Server;

[GeneratedCode("TextTemplatingFileGenerator", "")]
internal class RequestHeaders : IDictionary<string, StringValues>, ICollection<KeyValuePair<string, StringValues>>, IEnumerable<KeyValuePair<string, StringValues>>, IEnumerable
{
	private IDictionary<string, StringValues> _extra;

	private NativeRequestContext _requestMemoryBlob;

	private uint _flag0;

	private uint _flag1;

	private StringValues _Accept;

	private StringValues _AcceptCharset;

	private StringValues _AcceptEncoding;

	private StringValues _AcceptLanguage;

	private StringValues _Allow;

	private StringValues _Authorization;

	private StringValues _CacheControl;

	private StringValues _Connection;

	private StringValues _ContentEncoding;

	private StringValues _ContentLanguage;

	private StringValues _ContentLength;

	private StringValues _ContentLocation;

	private StringValues _ContentMd5;

	private StringValues _ContentRange;

	private StringValues _ContentType;

	private StringValues _Cookie;

	private StringValues _Date;

	private StringValues _Expect;

	private StringValues _Expires;

	private StringValues _From;

	private StringValues _Host;

	private StringValues _IfMatch;

	private StringValues _IfModifiedSince;

	private StringValues _IfNoneMatch;

	private StringValues _IfRange;

	private StringValues _IfUnmodifiedSince;

	private StringValues _KeepAlive;

	private StringValues _LastModified;

	private StringValues _MaxForwards;

	private StringValues _Pragma;

	private StringValues _ProxyAuthorization;

	private StringValues _Range;

	private StringValues _Referer;

	private StringValues _Te;

	private StringValues _Trailer;

	private StringValues _TransferEncoding;

	private StringValues _Translate;

	private StringValues _Upgrade;

	private StringValues _UserAgent;

	private StringValues _Via;

	private StringValues _Warning;

	private IDictionary<string, StringValues> Extra
	{
		get
		{
			if (_extra == null)
			{
				Dictionary<string, StringValues> dictionary = new Dictionary<string, StringValues>(StringComparer.OrdinalIgnoreCase);
				GetUnknownHeaders(dictionary);
				Interlocked.CompareExchange(ref _extra, dictionary, null);
			}
			return _extra;
		}
	}

	StringValues IDictionary<string, StringValues>.this[string key]
	{
		get
		{
			if (!PropertiesTryGetValue(key, out var value))
			{
				return Extra[key];
			}
			return value;
		}
		set
		{
			if (!PropertiesTrySetValue(key, value))
			{
				Extra[key] = value;
			}
		}
	}

	public ICollection<string> Keys => PropertiesKeys().Concat(Extra.Keys).ToArray();

	ICollection<StringValues> IDictionary<string, StringValues>.Values => PropertiesValues().Concat(Extra.Values).ToArray();

	public int Count => PropertiesKeys().Count() + Extra.Count;

	bool ICollection<KeyValuePair<string, StringValues>>.IsReadOnly => false;

	internal StringValues Accept
	{
		get
		{
			if ((_flag0 & 1) == 0)
			{
				string knownHeader = GetKnownHeader(HttpSysRequestHeader.Accept);
				if (knownHeader != null)
				{
					_Accept = knownHeader;
				}
				_flag0 |= 1u;
			}
			return _Accept;
		}
		set
		{
			_flag0 |= 1u;
			_Accept = value;
		}
	}

	internal StringValues AcceptCharset
	{
		get
		{
			if ((_flag0 & 2) == 0)
			{
				string knownHeader = GetKnownHeader(HttpSysRequestHeader.AcceptCharset);
				if (knownHeader != null)
				{
					_AcceptCharset = knownHeader;
				}
				_flag0 |= 2u;
			}
			return _AcceptCharset;
		}
		set
		{
			_flag0 |= 2u;
			_AcceptCharset = value;
		}
	}

	internal StringValues AcceptEncoding
	{
		get
		{
			if ((_flag0 & 4) == 0)
			{
				string knownHeader = GetKnownHeader(HttpSysRequestHeader.AcceptEncoding);
				if (knownHeader != null)
				{
					_AcceptEncoding = knownHeader;
				}
				_flag0 |= 4u;
			}
			return _AcceptEncoding;
		}
		set
		{
			_flag0 |= 4u;
			_AcceptEncoding = value;
		}
	}

	internal StringValues AcceptLanguage
	{
		get
		{
			if ((_flag0 & 8) == 0)
			{
				string knownHeader = GetKnownHeader(HttpSysRequestHeader.AcceptLanguage);
				if (knownHeader != null)
				{
					_AcceptLanguage = knownHeader;
				}
				_flag0 |= 8u;
			}
			return _AcceptLanguage;
		}
		set
		{
			_flag0 |= 8u;
			_AcceptLanguage = value;
		}
	}

	internal StringValues Allow
	{
		get
		{
			if ((_flag0 & 0x10) == 0)
			{
				string knownHeader = GetKnownHeader(HttpSysRequestHeader.Allow);
				if (knownHeader != null)
				{
					_Allow = knownHeader;
				}
				_flag0 |= 16u;
			}
			return _Allow;
		}
		set
		{
			_flag0 |= 16u;
			_Allow = value;
		}
	}

	internal StringValues Authorization
	{
		get
		{
			if ((_flag0 & 0x20) == 0)
			{
				string knownHeader = GetKnownHeader(HttpSysRequestHeader.Authorization);
				if (knownHeader != null)
				{
					_Authorization = knownHeader;
				}
				_flag0 |= 32u;
			}
			return _Authorization;
		}
		set
		{
			_flag0 |= 32u;
			_Authorization = value;
		}
	}

	internal StringValues CacheControl
	{
		get
		{
			if ((_flag0 & 0x40) == 0)
			{
				string knownHeader = GetKnownHeader(HttpSysRequestHeader.CacheControl);
				if (knownHeader != null)
				{
					_CacheControl = knownHeader;
				}
				_flag0 |= 64u;
			}
			return _CacheControl;
		}
		set
		{
			_flag0 |= 64u;
			_CacheControl = value;
		}
	}

	internal StringValues Connection
	{
		get
		{
			if ((_flag0 & 0x80) == 0)
			{
				string knownHeader = GetKnownHeader(HttpSysRequestHeader.Connection);
				if (knownHeader != null)
				{
					_Connection = knownHeader;
				}
				_flag0 |= 128u;
			}
			return _Connection;
		}
		set
		{
			_flag0 |= 128u;
			_Connection = value;
		}
	}

	internal StringValues ContentEncoding
	{
		get
		{
			if ((_flag0 & 0x100) == 0)
			{
				string knownHeader = GetKnownHeader(HttpSysRequestHeader.ContentEncoding);
				if (knownHeader != null)
				{
					_ContentEncoding = knownHeader;
				}
				_flag0 |= 256u;
			}
			return _ContentEncoding;
		}
		set
		{
			_flag0 |= 256u;
			_ContentEncoding = value;
		}
	}

	internal StringValues ContentLanguage
	{
		get
		{
			if ((_flag0 & 0x200) == 0)
			{
				string knownHeader = GetKnownHeader(HttpSysRequestHeader.ContentLanguage);
				if (knownHeader != null)
				{
					_ContentLanguage = knownHeader;
				}
				_flag0 |= 512u;
			}
			return _ContentLanguage;
		}
		set
		{
			_flag0 |= 512u;
			_ContentLanguage = value;
		}
	}

	internal StringValues ContentLength
	{
		get
		{
			if ((_flag0 & 0x400) == 0)
			{
				string knownHeader = GetKnownHeader(HttpSysRequestHeader.ContentLength);
				if (knownHeader != null)
				{
					_ContentLength = knownHeader;
				}
				_flag0 |= 1024u;
			}
			return _ContentLength;
		}
		set
		{
			_flag0 |= 1024u;
			_ContentLength = value;
		}
	}

	internal StringValues ContentLocation
	{
		get
		{
			if ((_flag0 & 0x800) == 0)
			{
				string knownHeader = GetKnownHeader(HttpSysRequestHeader.ContentLocation);
				if (knownHeader != null)
				{
					_ContentLocation = knownHeader;
				}
				_flag0 |= 2048u;
			}
			return _ContentLocation;
		}
		set
		{
			_flag0 |= 2048u;
			_ContentLocation = value;
		}
	}

	internal StringValues ContentMd5
	{
		get
		{
			if ((_flag0 & 0x1000) == 0)
			{
				string knownHeader = GetKnownHeader(HttpSysRequestHeader.ContentMd5);
				if (knownHeader != null)
				{
					_ContentMd5 = knownHeader;
				}
				_flag0 |= 4096u;
			}
			return _ContentMd5;
		}
		set
		{
			_flag0 |= 4096u;
			_ContentMd5 = value;
		}
	}

	internal StringValues ContentRange
	{
		get
		{
			if ((_flag0 & 0x2000) == 0)
			{
				string knownHeader = GetKnownHeader(HttpSysRequestHeader.ContentRange);
				if (knownHeader != null)
				{
					_ContentRange = knownHeader;
				}
				_flag0 |= 8192u;
			}
			return _ContentRange;
		}
		set
		{
			_flag0 |= 8192u;
			_ContentRange = value;
		}
	}

	internal StringValues ContentType
	{
		get
		{
			if ((_flag0 & 0x4000) == 0)
			{
				string knownHeader = GetKnownHeader(HttpSysRequestHeader.ContentType);
				if (knownHeader != null)
				{
					_ContentType = knownHeader;
				}
				_flag0 |= 16384u;
			}
			return _ContentType;
		}
		set
		{
			_flag0 |= 16384u;
			_ContentType = value;
		}
	}

	internal StringValues Cookie
	{
		get
		{
			if ((_flag0 & 0x8000) == 0)
			{
				string knownHeader = GetKnownHeader(HttpSysRequestHeader.Cookie);
				if (knownHeader != null)
				{
					_Cookie = knownHeader;
				}
				_flag0 |= 32768u;
			}
			return _Cookie;
		}
		set
		{
			_flag0 |= 32768u;
			_Cookie = value;
		}
	}

	internal StringValues Date
	{
		get
		{
			if ((_flag0 & 0x10000) == 0)
			{
				string knownHeader = GetKnownHeader(HttpSysRequestHeader.Date);
				if (knownHeader != null)
				{
					_Date = knownHeader;
				}
				_flag0 |= 65536u;
			}
			return _Date;
		}
		set
		{
			_flag0 |= 65536u;
			_Date = value;
		}
	}

	internal StringValues Expect
	{
		get
		{
			if ((_flag0 & 0x20000) == 0)
			{
				string knownHeader = GetKnownHeader(HttpSysRequestHeader.Expect);
				if (knownHeader != null)
				{
					_Expect = knownHeader;
				}
				_flag0 |= 131072u;
			}
			return _Expect;
		}
		set
		{
			_flag0 |= 131072u;
			_Expect = value;
		}
	}

	internal StringValues Expires
	{
		get
		{
			if ((_flag0 & 0x40000) == 0)
			{
				string knownHeader = GetKnownHeader(HttpSysRequestHeader.Expires);
				if (knownHeader != null)
				{
					_Expires = knownHeader;
				}
				_flag0 |= 262144u;
			}
			return _Expires;
		}
		set
		{
			_flag0 |= 262144u;
			_Expires = value;
		}
	}

	internal StringValues From
	{
		get
		{
			if ((_flag0 & 0x80000) == 0)
			{
				string knownHeader = GetKnownHeader(HttpSysRequestHeader.From);
				if (knownHeader != null)
				{
					_From = knownHeader;
				}
				_flag0 |= 524288u;
			}
			return _From;
		}
		set
		{
			_flag0 |= 524288u;
			_From = value;
		}
	}

	internal StringValues Host
	{
		get
		{
			if ((_flag0 & 0x100000) == 0)
			{
				string knownHeader = GetKnownHeader(HttpSysRequestHeader.Host);
				if (knownHeader != null)
				{
					_Host = knownHeader;
				}
				_flag0 |= 1048576u;
			}
			return _Host;
		}
		set
		{
			_flag0 |= 1048576u;
			_Host = value;
		}
	}

	internal StringValues IfMatch
	{
		get
		{
			if ((_flag0 & 0x200000) == 0)
			{
				string knownHeader = GetKnownHeader(HttpSysRequestHeader.IfMatch);
				if (knownHeader != null)
				{
					_IfMatch = knownHeader;
				}
				_flag0 |= 2097152u;
			}
			return _IfMatch;
		}
		set
		{
			_flag0 |= 2097152u;
			_IfMatch = value;
		}
	}

	internal StringValues IfModifiedSince
	{
		get
		{
			if ((_flag0 & 0x400000) == 0)
			{
				string knownHeader = GetKnownHeader(HttpSysRequestHeader.IfModifiedSince);
				if (knownHeader != null)
				{
					_IfModifiedSince = knownHeader;
				}
				_flag0 |= 4194304u;
			}
			return _IfModifiedSince;
		}
		set
		{
			_flag0 |= 4194304u;
			_IfModifiedSince = value;
		}
	}

	internal StringValues IfNoneMatch
	{
		get
		{
			if ((_flag0 & 0x800000) == 0)
			{
				string knownHeader = GetKnownHeader(HttpSysRequestHeader.IfNoneMatch);
				if (knownHeader != null)
				{
					_IfNoneMatch = knownHeader;
				}
				_flag0 |= 8388608u;
			}
			return _IfNoneMatch;
		}
		set
		{
			_flag0 |= 8388608u;
			_IfNoneMatch = value;
		}
	}

	internal StringValues IfRange
	{
		get
		{
			if ((_flag0 & 0x1000000) == 0)
			{
				string knownHeader = GetKnownHeader(HttpSysRequestHeader.IfRange);
				if (knownHeader != null)
				{
					_IfRange = knownHeader;
				}
				_flag0 |= 16777216u;
			}
			return _IfRange;
		}
		set
		{
			_flag0 |= 16777216u;
			_IfRange = value;
		}
	}

	internal StringValues IfUnmodifiedSince
	{
		get
		{
			if ((_flag0 & 0x2000000) == 0)
			{
				string knownHeader = GetKnownHeader(HttpSysRequestHeader.IfUnmodifiedSince);
				if (knownHeader != null)
				{
					_IfUnmodifiedSince = knownHeader;
				}
				_flag0 |= 33554432u;
			}
			return _IfUnmodifiedSince;
		}
		set
		{
			_flag0 |= 33554432u;
			_IfUnmodifiedSince = value;
		}
	}

	internal StringValues KeepAlive
	{
		get
		{
			if ((_flag0 & 0x4000000) == 0)
			{
				string knownHeader = GetKnownHeader(HttpSysRequestHeader.KeepAlive);
				if (knownHeader != null)
				{
					_KeepAlive = knownHeader;
				}
				_flag0 |= 67108864u;
			}
			return _KeepAlive;
		}
		set
		{
			_flag0 |= 67108864u;
			_KeepAlive = value;
		}
	}

	internal StringValues LastModified
	{
		get
		{
			if ((_flag0 & 0x8000000) == 0)
			{
				string knownHeader = GetKnownHeader(HttpSysRequestHeader.LastModified);
				if (knownHeader != null)
				{
					_LastModified = knownHeader;
				}
				_flag0 |= 134217728u;
			}
			return _LastModified;
		}
		set
		{
			_flag0 |= 134217728u;
			_LastModified = value;
		}
	}

	internal StringValues MaxForwards
	{
		get
		{
			if ((_flag0 & 0x10000000) == 0)
			{
				string knownHeader = GetKnownHeader(HttpSysRequestHeader.MaxForwards);
				if (knownHeader != null)
				{
					_MaxForwards = knownHeader;
				}
				_flag0 |= 268435456u;
			}
			return _MaxForwards;
		}
		set
		{
			_flag0 |= 268435456u;
			_MaxForwards = value;
		}
	}

	internal StringValues Pragma
	{
		get
		{
			if ((_flag0 & 0x20000000) == 0)
			{
				string knownHeader = GetKnownHeader(HttpSysRequestHeader.Pragma);
				if (knownHeader != null)
				{
					_Pragma = knownHeader;
				}
				_flag0 |= 536870912u;
			}
			return _Pragma;
		}
		set
		{
			_flag0 |= 536870912u;
			_Pragma = value;
		}
	}

	internal StringValues ProxyAuthorization
	{
		get
		{
			if ((_flag0 & 0x40000000) == 0)
			{
				string knownHeader = GetKnownHeader(HttpSysRequestHeader.ProxyAuthorization);
				if (knownHeader != null)
				{
					_ProxyAuthorization = knownHeader;
				}
				_flag0 |= 1073741824u;
			}
			return _ProxyAuthorization;
		}
		set
		{
			_flag0 |= 1073741824u;
			_ProxyAuthorization = value;
		}
	}

	internal StringValues Range
	{
		get
		{
			if ((_flag0 & 0x80000000u) == 0)
			{
				string knownHeader = GetKnownHeader(HttpSysRequestHeader.Range);
				if (knownHeader != null)
				{
					_Range = knownHeader;
				}
				_flag0 |= 2147483648u;
			}
			return _Range;
		}
		set
		{
			_flag0 |= 2147483648u;
			_Range = value;
		}
	}

	internal StringValues Referer
	{
		get
		{
			if ((_flag1 & 1) == 0)
			{
				string knownHeader = GetKnownHeader(HttpSysRequestHeader.Referer);
				if (knownHeader != null)
				{
					_Referer = knownHeader;
				}
				_flag1 |= 1u;
			}
			return _Referer;
		}
		set
		{
			_flag1 |= 1u;
			_Referer = value;
		}
	}

	internal StringValues Te
	{
		get
		{
			if ((_flag1 & 2) == 0)
			{
				string knownHeader = GetKnownHeader(HttpSysRequestHeader.Te);
				if (knownHeader != null)
				{
					_Te = knownHeader;
				}
				_flag1 |= 2u;
			}
			return _Te;
		}
		set
		{
			_flag1 |= 2u;
			_Te = value;
		}
	}

	internal StringValues Trailer
	{
		get
		{
			if ((_flag1 & 4) == 0)
			{
				string knownHeader = GetKnownHeader(HttpSysRequestHeader.Trailer);
				if (knownHeader != null)
				{
					_Trailer = knownHeader;
				}
				_flag1 |= 4u;
			}
			return _Trailer;
		}
		set
		{
			_flag1 |= 4u;
			_Trailer = value;
		}
	}

	internal StringValues TransferEncoding
	{
		get
		{
			if ((_flag1 & 8) == 0)
			{
				string knownHeader = GetKnownHeader(HttpSysRequestHeader.TransferEncoding);
				if (knownHeader != null)
				{
					_TransferEncoding = knownHeader;
				}
				_flag1 |= 8u;
			}
			return _TransferEncoding;
		}
		set
		{
			_flag1 |= 8u;
			_TransferEncoding = value;
		}
	}

	internal StringValues Translate
	{
		get
		{
			if ((_flag1 & 0x10) == 0)
			{
				string knownHeader = GetKnownHeader(HttpSysRequestHeader.Translate);
				if (knownHeader != null)
				{
					_Translate = knownHeader;
				}
				_flag1 |= 16u;
			}
			return _Translate;
		}
		set
		{
			_flag1 |= 16u;
			_Translate = value;
		}
	}

	internal StringValues Upgrade
	{
		get
		{
			if ((_flag1 & 0x20) == 0)
			{
				string knownHeader = GetKnownHeader(HttpSysRequestHeader.Upgrade);
				if (knownHeader != null)
				{
					_Upgrade = knownHeader;
				}
				_flag1 |= 32u;
			}
			return _Upgrade;
		}
		set
		{
			_flag1 |= 32u;
			_Upgrade = value;
		}
	}

	internal StringValues UserAgent
	{
		get
		{
			if ((_flag1 & 0x40) == 0)
			{
				string knownHeader = GetKnownHeader(HttpSysRequestHeader.UserAgent);
				if (knownHeader != null)
				{
					_UserAgent = knownHeader;
				}
				_flag1 |= 64u;
			}
			return _UserAgent;
		}
		set
		{
			_flag1 |= 64u;
			_UserAgent = value;
		}
	}

	internal StringValues Via
	{
		get
		{
			if ((_flag1 & 0x80) == 0)
			{
				string knownHeader = GetKnownHeader(HttpSysRequestHeader.Via);
				if (knownHeader != null)
				{
					_Via = knownHeader;
				}
				_flag1 |= 128u;
			}
			return _Via;
		}
		set
		{
			_flag1 |= 128u;
			_Via = value;
		}
	}

	internal StringValues Warning
	{
		get
		{
			if ((_flag1 & 0x100) == 0)
			{
				string knownHeader = GetKnownHeader(HttpSysRequestHeader.Warning);
				if (knownHeader != null)
				{
					_Warning = knownHeader;
				}
				_flag1 |= 256u;
			}
			return _Warning;
		}
		set
		{
			_flag1 |= 256u;
			_Warning = value;
		}
	}

	internal RequestHeaders(NativeRequestContext requestMemoryBlob)
	{
		_requestMemoryBlob = requestMemoryBlob;
	}

	private string GetKnownHeader(HttpSysRequestHeader header)
	{
		return _requestMemoryBlob.GetKnownHeader(header);
	}

	private void GetUnknownHeaders(IDictionary<string, StringValues> extra)
	{
		_requestMemoryBlob.GetUnknownHeaders(extra);
	}

	void IDictionary<string, StringValues>.Add(string key, StringValues value)
	{
		if (!PropertiesTrySetValue(key, value))
		{
			Extra.Add(key, value);
		}
	}

	public bool ContainsKey(string key)
	{
		if (!PropertiesContainsKey(key))
		{
			return Extra.ContainsKey(key);
		}
		return true;
	}

	public bool Remove(string key)
	{
		if (!PropertiesTryRemove(key))
		{
			return Extra.Remove(key);
		}
		return true;
	}

	public bool TryGetValue(string key, out StringValues value)
	{
		if (!PropertiesTryGetValue(key, out value))
		{
			return Extra.TryGetValue(key, out value);
		}
		return true;
	}

	void ICollection<KeyValuePair<string, StringValues>>.Add(KeyValuePair<string, StringValues> item)
	{
		((IDictionary<string, object>)this).Add(item.Key, item.Value);
	}

	void ICollection<KeyValuePair<string, StringValues>>.Clear()
	{
		foreach (string item in PropertiesKeys())
		{
			PropertiesTryRemove(item);
		}
		Extra.Clear();
	}

	bool ICollection<KeyValuePair<string, StringValues>>.Contains(KeyValuePair<string, StringValues> item)
	{
		if (((IDictionary<string, object>)this).TryGetValue(item.Key, out var value))
		{
			return object.Equals(value, item.Value);
		}
		return false;
	}

	void ICollection<KeyValuePair<string, StringValues>>.CopyTo(KeyValuePair<string, StringValues>[] array, int arrayIndex)
	{
		PropertiesEnumerable().Concat(Extra).ToArray().CopyTo(array, arrayIndex);
	}

	bool ICollection<KeyValuePair<string, StringValues>>.Remove(KeyValuePair<string, StringValues> item)
	{
		if (((ICollection<KeyValuePair<string, StringValues>>)this).Contains(item))
		{
			return ((IDictionary<string, StringValues>)this).Remove(item.Key);
		}
		return false;
	}

	IEnumerator<KeyValuePair<string, StringValues>> IEnumerable<KeyValuePair<string, StringValues>>.GetEnumerator()
	{
		return PropertiesEnumerable().Concat(Extra).GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return ((IEnumerable<KeyValuePair<string, StringValues>>)this).GetEnumerator();
	}

	private bool PropertiesContainsKey(string key)
	{
		switch (key.Length)
		{
		case 2:
			if (string.Equals(key, "Te", StringComparison.OrdinalIgnoreCase))
			{
				return Te.Count > 0;
			}
			break;
		case 3:
			if (string.Equals(key, "Via", StringComparison.OrdinalIgnoreCase))
			{
				return Via.Count > 0;
			}
			break;
		case 4:
			if (string.Equals(key, "Date", StringComparison.OrdinalIgnoreCase))
			{
				return Date.Count > 0;
			}
			if (string.Equals(key, "From", StringComparison.OrdinalIgnoreCase))
			{
				return From.Count > 0;
			}
			if (string.Equals(key, "Host", StringComparison.OrdinalIgnoreCase))
			{
				return Host.Count > 0;
			}
			break;
		case 5:
			if (string.Equals(key, "Allow", StringComparison.OrdinalIgnoreCase))
			{
				return Allow.Count > 0;
			}
			if (string.Equals(key, "Range", StringComparison.OrdinalIgnoreCase))
			{
				return Range.Count > 0;
			}
			break;
		case 6:
			if (string.Equals(key, "Accept", StringComparison.OrdinalIgnoreCase))
			{
				return Accept.Count > 0;
			}
			if (string.Equals(key, "Cookie", StringComparison.OrdinalIgnoreCase))
			{
				return Cookie.Count > 0;
			}
			if (string.Equals(key, "Expect", StringComparison.OrdinalIgnoreCase))
			{
				return Expect.Count > 0;
			}
			if (string.Equals(key, "Pragma", StringComparison.OrdinalIgnoreCase))
			{
				return Pragma.Count > 0;
			}
			break;
		case 7:
			if (string.Equals(key, "Expires", StringComparison.OrdinalIgnoreCase))
			{
				return Expires.Count > 0;
			}
			if (string.Equals(key, "Referer", StringComparison.OrdinalIgnoreCase))
			{
				return Referer.Count > 0;
			}
			if (string.Equals(key, "Trailer", StringComparison.OrdinalIgnoreCase))
			{
				return Trailer.Count > 0;
			}
			if (string.Equals(key, "Upgrade", StringComparison.OrdinalIgnoreCase))
			{
				return Upgrade.Count > 0;
			}
			if (string.Equals(key, "Warning", StringComparison.OrdinalIgnoreCase))
			{
				return Warning.Count > 0;
			}
			break;
		case 8:
			if (string.Equals(key, "If-Match", StringComparison.OrdinalIgnoreCase))
			{
				return IfMatch.Count > 0;
			}
			if (string.Equals(key, "If-Range", StringComparison.OrdinalIgnoreCase))
			{
				return IfRange.Count > 0;
			}
			break;
		case 9:
			if (string.Equals(key, "Translate", StringComparison.OrdinalIgnoreCase))
			{
				return Translate.Count > 0;
			}
			break;
		case 10:
			if (string.Equals(key, "Connection", StringComparison.OrdinalIgnoreCase))
			{
				return Connection.Count > 0;
			}
			if (string.Equals(key, "Keep-Alive", StringComparison.OrdinalIgnoreCase))
			{
				return KeepAlive.Count > 0;
			}
			if (string.Equals(key, "User-Agent", StringComparison.OrdinalIgnoreCase))
			{
				return UserAgent.Count > 0;
			}
			break;
		case 11:
			if (string.Equals(key, "Content-Md5", StringComparison.OrdinalIgnoreCase))
			{
				return ContentMd5.Count > 0;
			}
			break;
		case 12:
			if (string.Equals(key, "Content-Type", StringComparison.OrdinalIgnoreCase))
			{
				return ContentType.Count > 0;
			}
			if (string.Equals(key, "Max-Forwards", StringComparison.OrdinalIgnoreCase))
			{
				return MaxForwards.Count > 0;
			}
			break;
		case 13:
			if (string.Equals(key, "Authorization", StringComparison.OrdinalIgnoreCase))
			{
				return Authorization.Count > 0;
			}
			if (string.Equals(key, "Cache-Control", StringComparison.OrdinalIgnoreCase))
			{
				return CacheControl.Count > 0;
			}
			if (string.Equals(key, "Content-Range", StringComparison.OrdinalIgnoreCase))
			{
				return ContentRange.Count > 0;
			}
			if (string.Equals(key, "If-None-Match", StringComparison.OrdinalIgnoreCase))
			{
				return IfNoneMatch.Count > 0;
			}
			if (string.Equals(key, "Last-Modified", StringComparison.OrdinalIgnoreCase))
			{
				return LastModified.Count > 0;
			}
			break;
		case 14:
			if (string.Equals(key, "Accept-Charset", StringComparison.OrdinalIgnoreCase))
			{
				return AcceptCharset.Count > 0;
			}
			if (string.Equals(key, "Content-Length", StringComparison.OrdinalIgnoreCase))
			{
				return ContentLength.Count > 0;
			}
			break;
		case 15:
			if (string.Equals(key, "Accept-Encoding", StringComparison.OrdinalIgnoreCase))
			{
				return AcceptEncoding.Count > 0;
			}
			if (string.Equals(key, "Accept-Language", StringComparison.OrdinalIgnoreCase))
			{
				return AcceptLanguage.Count > 0;
			}
			break;
		case 16:
			if (string.Equals(key, "Content-Encoding", StringComparison.OrdinalIgnoreCase))
			{
				return ContentEncoding.Count > 0;
			}
			if (string.Equals(key, "Content-Language", StringComparison.OrdinalIgnoreCase))
			{
				return ContentLanguage.Count > 0;
			}
			if (string.Equals(key, "Content-Location", StringComparison.OrdinalIgnoreCase))
			{
				return ContentLocation.Count > 0;
			}
			break;
		case 17:
			if (string.Equals(key, "If-Modified-Since", StringComparison.OrdinalIgnoreCase))
			{
				return IfModifiedSince.Count > 0;
			}
			if (string.Equals(key, "Transfer-Encoding", StringComparison.OrdinalIgnoreCase))
			{
				return TransferEncoding.Count > 0;
			}
			break;
		case 19:
			if (string.Equals(key, "If-Unmodified-Since", StringComparison.OrdinalIgnoreCase))
			{
				return IfUnmodifiedSince.Count > 0;
			}
			if (string.Equals(key, "Proxy-Authorization", StringComparison.OrdinalIgnoreCase))
			{
				return ProxyAuthorization.Count > 0;
			}
			break;
		}
		return false;
	}

	private bool PropertiesTryGetValue(string key, out StringValues value)
	{
		switch (key.Length)
		{
		case 2:
			if (string.Equals(key, "Te", StringComparison.OrdinalIgnoreCase))
			{
				value = Te;
				return value.Count > 0;
			}
			break;
		case 3:
			if (string.Equals(key, "Via", StringComparison.OrdinalIgnoreCase))
			{
				value = Via;
				return value.Count > 0;
			}
			break;
		case 4:
			if (string.Equals(key, "Date", StringComparison.OrdinalIgnoreCase))
			{
				value = Date;
				return value.Count > 0;
			}
			if (string.Equals(key, "From", StringComparison.OrdinalIgnoreCase))
			{
				value = From;
				return value.Count > 0;
			}
			if (string.Equals(key, "Host", StringComparison.OrdinalIgnoreCase))
			{
				value = Host;
				return value.Count > 0;
			}
			break;
		case 5:
			if (string.Equals(key, "Allow", StringComparison.OrdinalIgnoreCase))
			{
				value = Allow;
				return value.Count > 0;
			}
			if (string.Equals(key, "Range", StringComparison.OrdinalIgnoreCase))
			{
				value = Range;
				return value.Count > 0;
			}
			break;
		case 6:
			if (string.Equals(key, "Accept", StringComparison.OrdinalIgnoreCase))
			{
				value = Accept;
				return value.Count > 0;
			}
			if (string.Equals(key, "Cookie", StringComparison.OrdinalIgnoreCase))
			{
				value = Cookie;
				return value.Count > 0;
			}
			if (string.Equals(key, "Expect", StringComparison.OrdinalIgnoreCase))
			{
				value = Expect;
				return value.Count > 0;
			}
			if (string.Equals(key, "Pragma", StringComparison.OrdinalIgnoreCase))
			{
				value = Pragma;
				return value.Count > 0;
			}
			break;
		case 7:
			if (string.Equals(key, "Expires", StringComparison.OrdinalIgnoreCase))
			{
				value = Expires;
				return value.Count > 0;
			}
			if (string.Equals(key, "Referer", StringComparison.OrdinalIgnoreCase))
			{
				value = Referer;
				return value.Count > 0;
			}
			if (string.Equals(key, "Trailer", StringComparison.OrdinalIgnoreCase))
			{
				value = Trailer;
				return value.Count > 0;
			}
			if (string.Equals(key, "Upgrade", StringComparison.OrdinalIgnoreCase))
			{
				value = Upgrade;
				return value.Count > 0;
			}
			if (string.Equals(key, "Warning", StringComparison.OrdinalIgnoreCase))
			{
				value = Warning;
				return value.Count > 0;
			}
			break;
		case 8:
			if (string.Equals(key, "If-Match", StringComparison.OrdinalIgnoreCase))
			{
				value = IfMatch;
				return value.Count > 0;
			}
			if (string.Equals(key, "If-Range", StringComparison.OrdinalIgnoreCase))
			{
				value = IfRange;
				return value.Count > 0;
			}
			break;
		case 9:
			if (string.Equals(key, "Translate", StringComparison.OrdinalIgnoreCase))
			{
				value = Translate;
				return value.Count > 0;
			}
			break;
		case 10:
			if (string.Equals(key, "Connection", StringComparison.OrdinalIgnoreCase))
			{
				value = Connection;
				return value.Count > 0;
			}
			if (string.Equals(key, "Keep-Alive", StringComparison.OrdinalIgnoreCase))
			{
				value = KeepAlive;
				return value.Count > 0;
			}
			if (string.Equals(key, "User-Agent", StringComparison.OrdinalIgnoreCase))
			{
				value = UserAgent;
				return value.Count > 0;
			}
			break;
		case 11:
			if (string.Equals(key, "Content-Md5", StringComparison.OrdinalIgnoreCase))
			{
				value = ContentMd5;
				return value.Count > 0;
			}
			break;
		case 12:
			if (string.Equals(key, "Content-Type", StringComparison.OrdinalIgnoreCase))
			{
				value = ContentType;
				return value.Count > 0;
			}
			if (string.Equals(key, "Max-Forwards", StringComparison.OrdinalIgnoreCase))
			{
				value = MaxForwards;
				return value.Count > 0;
			}
			break;
		case 13:
			if (string.Equals(key, "Authorization", StringComparison.OrdinalIgnoreCase))
			{
				value = Authorization;
				return value.Count > 0;
			}
			if (string.Equals(key, "Cache-Control", StringComparison.OrdinalIgnoreCase))
			{
				value = CacheControl;
				return value.Count > 0;
			}
			if (string.Equals(key, "Content-Range", StringComparison.OrdinalIgnoreCase))
			{
				value = ContentRange;
				return value.Count > 0;
			}
			if (string.Equals(key, "If-None-Match", StringComparison.OrdinalIgnoreCase))
			{
				value = IfNoneMatch;
				return value.Count > 0;
			}
			if (string.Equals(key, "Last-Modified", StringComparison.OrdinalIgnoreCase))
			{
				value = LastModified;
				return value.Count > 0;
			}
			break;
		case 14:
			if (string.Equals(key, "Accept-Charset", StringComparison.OrdinalIgnoreCase))
			{
				value = AcceptCharset;
				return value.Count > 0;
			}
			if (string.Equals(key, "Content-Length", StringComparison.OrdinalIgnoreCase))
			{
				value = ContentLength;
				return value.Count > 0;
			}
			break;
		case 15:
			if (string.Equals(key, "Accept-Encoding", StringComparison.OrdinalIgnoreCase))
			{
				value = AcceptEncoding;
				return value.Count > 0;
			}
			if (string.Equals(key, "Accept-Language", StringComparison.OrdinalIgnoreCase))
			{
				value = AcceptLanguage;
				return value.Count > 0;
			}
			break;
		case 16:
			if (string.Equals(key, "Content-Encoding", StringComparison.OrdinalIgnoreCase))
			{
				value = ContentEncoding;
				return value.Count > 0;
			}
			if (string.Equals(key, "Content-Language", StringComparison.OrdinalIgnoreCase))
			{
				value = ContentLanguage;
				return value.Count > 0;
			}
			if (string.Equals(key, "Content-Location", StringComparison.OrdinalIgnoreCase))
			{
				value = ContentLocation;
				return value.Count > 0;
			}
			break;
		case 17:
			if (string.Equals(key, "If-Modified-Since", StringComparison.OrdinalIgnoreCase))
			{
				value = IfModifiedSince;
				return value.Count > 0;
			}
			if (string.Equals(key, "Transfer-Encoding", StringComparison.OrdinalIgnoreCase))
			{
				value = TransferEncoding;
				return value.Count > 0;
			}
			break;
		case 19:
			if (string.Equals(key, "If-Unmodified-Since", StringComparison.OrdinalIgnoreCase))
			{
				value = IfUnmodifiedSince;
				return value.Count > 0;
			}
			if (string.Equals(key, "Proxy-Authorization", StringComparison.OrdinalIgnoreCase))
			{
				value = ProxyAuthorization;
				return value.Count > 0;
			}
			break;
		}
		value = StringValues.Empty;
		return false;
	}

	private bool PropertiesTrySetValue(string key, StringValues value)
	{
		switch (key.Length)
		{
		case 2:
			if (string.Equals(key, "Te", StringComparison.OrdinalIgnoreCase))
			{
				_flag1 |= 2u;
				Te = value;
				return true;
			}
			break;
		case 3:
			if (string.Equals(key, "Via", StringComparison.OrdinalIgnoreCase))
			{
				_flag1 |= 128u;
				Via = value;
				return true;
			}
			break;
		case 4:
			if (string.Equals(key, "Date", StringComparison.OrdinalIgnoreCase))
			{
				_flag0 |= 65536u;
				Date = value;
				return true;
			}
			if (string.Equals(key, "From", StringComparison.OrdinalIgnoreCase))
			{
				_flag0 |= 524288u;
				From = value;
				return true;
			}
			if (string.Equals(key, "Host", StringComparison.OrdinalIgnoreCase))
			{
				_flag0 |= 1048576u;
				Host = value;
				return true;
			}
			break;
		case 5:
			if (string.Equals(key, "Allow", StringComparison.OrdinalIgnoreCase))
			{
				_flag0 |= 16u;
				Allow = value;
				return true;
			}
			if (string.Equals(key, "Range", StringComparison.OrdinalIgnoreCase))
			{
				_flag0 |= 2147483648u;
				Range = value;
				return true;
			}
			break;
		case 6:
			if (string.Equals(key, "Accept", StringComparison.OrdinalIgnoreCase))
			{
				_flag0 |= 1u;
				Accept = value;
				return true;
			}
			if (string.Equals(key, "Cookie", StringComparison.OrdinalIgnoreCase))
			{
				_flag0 |= 32768u;
				Cookie = value;
				return true;
			}
			if (string.Equals(key, "Expect", StringComparison.OrdinalIgnoreCase))
			{
				_flag0 |= 131072u;
				Expect = value;
				return true;
			}
			if (string.Equals(key, "Pragma", StringComparison.OrdinalIgnoreCase))
			{
				_flag0 |= 536870912u;
				Pragma = value;
				return true;
			}
			break;
		case 7:
			if (string.Equals(key, "Expires", StringComparison.OrdinalIgnoreCase))
			{
				_flag0 |= 262144u;
				Expires = value;
				return true;
			}
			if (string.Equals(key, "Referer", StringComparison.OrdinalIgnoreCase))
			{
				_flag1 |= 1u;
				Referer = value;
				return true;
			}
			if (string.Equals(key, "Trailer", StringComparison.OrdinalIgnoreCase))
			{
				_flag1 |= 4u;
				Trailer = value;
				return true;
			}
			if (string.Equals(key, "Upgrade", StringComparison.OrdinalIgnoreCase))
			{
				_flag1 |= 32u;
				Upgrade = value;
				return true;
			}
			if (string.Equals(key, "Warning", StringComparison.OrdinalIgnoreCase))
			{
				_flag1 |= 256u;
				Warning = value;
				return true;
			}
			break;
		case 8:
			if (string.Equals(key, "If-Match", StringComparison.OrdinalIgnoreCase))
			{
				_flag0 |= 2097152u;
				IfMatch = value;
				return true;
			}
			if (string.Equals(key, "If-Range", StringComparison.OrdinalIgnoreCase))
			{
				_flag0 |= 16777216u;
				IfRange = value;
				return true;
			}
			break;
		case 9:
			if (string.Equals(key, "Translate", StringComparison.OrdinalIgnoreCase))
			{
				_flag1 |= 16u;
				Translate = value;
				return true;
			}
			break;
		case 10:
			if (string.Equals(key, "Connection", StringComparison.OrdinalIgnoreCase))
			{
				_flag0 |= 128u;
				Connection = value;
				return true;
			}
			if (string.Equals(key, "Keep-Alive", StringComparison.OrdinalIgnoreCase))
			{
				_flag0 |= 67108864u;
				KeepAlive = value;
				return true;
			}
			if (string.Equals(key, "User-Agent", StringComparison.OrdinalIgnoreCase))
			{
				_flag1 |= 64u;
				UserAgent = value;
				return true;
			}
			break;
		case 11:
			if (string.Equals(key, "Content-Md5", StringComparison.OrdinalIgnoreCase))
			{
				_flag0 |= 4096u;
				ContentMd5 = value;
				return true;
			}
			break;
		case 12:
			if (string.Equals(key, "Content-Type", StringComparison.OrdinalIgnoreCase))
			{
				_flag0 |= 16384u;
				ContentType = value;
				return true;
			}
			if (string.Equals(key, "Max-Forwards", StringComparison.OrdinalIgnoreCase))
			{
				_flag0 |= 268435456u;
				MaxForwards = value;
				return true;
			}
			break;
		case 13:
			if (string.Equals(key, "Authorization", StringComparison.OrdinalIgnoreCase))
			{
				_flag0 |= 32u;
				Authorization = value;
				return true;
			}
			if (string.Equals(key, "Cache-Control", StringComparison.OrdinalIgnoreCase))
			{
				_flag0 |= 64u;
				CacheControl = value;
				return true;
			}
			if (string.Equals(key, "Content-Range", StringComparison.OrdinalIgnoreCase))
			{
				_flag0 |= 8192u;
				ContentRange = value;
				return true;
			}
			if (string.Equals(key, "If-None-Match", StringComparison.OrdinalIgnoreCase))
			{
				_flag0 |= 8388608u;
				IfNoneMatch = value;
				return true;
			}
			if (string.Equals(key, "Last-Modified", StringComparison.OrdinalIgnoreCase))
			{
				_flag0 |= 134217728u;
				LastModified = value;
				return true;
			}
			break;
		case 14:
			if (string.Equals(key, "Accept-Charset", StringComparison.OrdinalIgnoreCase))
			{
				_flag0 |= 2u;
				AcceptCharset = value;
				return true;
			}
			if (string.Equals(key, "Content-Length", StringComparison.OrdinalIgnoreCase))
			{
				_flag0 |= 1024u;
				ContentLength = value;
				return true;
			}
			break;
		case 15:
			if (string.Equals(key, "Accept-Encoding", StringComparison.OrdinalIgnoreCase))
			{
				_flag0 |= 4u;
				AcceptEncoding = value;
				return true;
			}
			if (string.Equals(key, "Accept-Language", StringComparison.OrdinalIgnoreCase))
			{
				_flag0 |= 8u;
				AcceptLanguage = value;
				return true;
			}
			break;
		case 16:
			if (string.Equals(key, "Content-Encoding", StringComparison.OrdinalIgnoreCase))
			{
				_flag0 |= 256u;
				ContentEncoding = value;
				return true;
			}
			if (string.Equals(key, "Content-Language", StringComparison.OrdinalIgnoreCase))
			{
				_flag0 |= 512u;
				ContentLanguage = value;
				return true;
			}
			if (string.Equals(key, "Content-Location", StringComparison.OrdinalIgnoreCase))
			{
				_flag0 |= 2048u;
				ContentLocation = value;
				return true;
			}
			break;
		case 17:
			if (string.Equals(key, "If-Modified-Since", StringComparison.OrdinalIgnoreCase))
			{
				_flag0 |= 4194304u;
				IfModifiedSince = value;
				return true;
			}
			if (string.Equals(key, "Transfer-Encoding", StringComparison.OrdinalIgnoreCase))
			{
				_flag1 |= 8u;
				TransferEncoding = value;
				return true;
			}
			break;
		case 19:
			if (string.Equals(key, "If-Unmodified-Since", StringComparison.OrdinalIgnoreCase))
			{
				_flag0 |= 33554432u;
				IfUnmodifiedSince = value;
				return true;
			}
			if (string.Equals(key, "Proxy-Authorization", StringComparison.OrdinalIgnoreCase))
			{
				_flag0 |= 1073741824u;
				ProxyAuthorization = value;
				return true;
			}
			break;
		}
		return false;
	}

	private bool PropertiesTryRemove(string key)
	{
		switch (key.Length)
		{
		case 2:
			if (_Te.Count > 0 && string.Equals(key, "Te", StringComparison.Ordinal))
			{
				bool result12 = (_flag1 & 2) != 0;
				Te = StringValues.Empty;
				return result12;
			}
			break;
		case 3:
			if (_Via.Count > 0 && string.Equals(key, "Via", StringComparison.Ordinal))
			{
				bool result24 = (_flag1 & 0x80) != 0;
				Via = StringValues.Empty;
				return result24;
			}
			break;
		case 4:
			if (_Date.Count > 0 && string.Equals(key, "Date", StringComparison.Ordinal))
			{
				bool result39 = (_flag0 & 0x10000) != 0;
				Date = StringValues.Empty;
				return result39;
			}
			if (_From.Count > 0 && string.Equals(key, "From", StringComparison.Ordinal))
			{
				bool result40 = (_flag0 & 0x80000) != 0;
				From = StringValues.Empty;
				return result40;
			}
			if (_Host.Count > 0 && string.Equals(key, "Host", StringComparison.Ordinal))
			{
				bool result41 = (_flag0 & 0x100000) != 0;
				Host = StringValues.Empty;
				return result41;
			}
			break;
		case 5:
			if (_Allow.Count > 0 && string.Equals(key, "Allow", StringComparison.Ordinal))
			{
				bool result21 = (_flag0 & 0x10) != 0;
				Allow = StringValues.Empty;
				return result21;
			}
			if (_Range.Count > 0 && string.Equals(key, "Range", StringComparison.Ordinal))
			{
				bool result22 = (_flag0 & 0x80000000u) != 0;
				Range = StringValues.Empty;
				return result22;
			}
			break;
		case 6:
			if (_Accept.Count > 0 && string.Equals(key, "Accept", StringComparison.Ordinal))
			{
				bool result3 = (_flag0 & 1) != 0;
				Accept = StringValues.Empty;
				return result3;
			}
			if (_Cookie.Count > 0 && string.Equals(key, "Cookie", StringComparison.Ordinal))
			{
				bool result4 = (_flag0 & 0x8000) != 0;
				Cookie = StringValues.Empty;
				return result4;
			}
			if (_Expect.Count > 0 && string.Equals(key, "Expect", StringComparison.Ordinal))
			{
				bool result5 = (_flag0 & 0x20000) != 0;
				Expect = StringValues.Empty;
				return result5;
			}
			if (_Pragma.Count > 0 && string.Equals(key, "Pragma", StringComparison.Ordinal))
			{
				bool result6 = (_flag0 & 0x20000000) != 0;
				Pragma = StringValues.Empty;
				return result6;
			}
			break;
		case 7:
			if (_Expires.Count > 0 && string.Equals(key, "Expires", StringComparison.Ordinal))
			{
				bool result32 = (_flag0 & 0x40000) != 0;
				Expires = StringValues.Empty;
				return result32;
			}
			if (_Referer.Count > 0 && string.Equals(key, "Referer", StringComparison.Ordinal))
			{
				bool result33 = (_flag1 & 1) != 0;
				Referer = StringValues.Empty;
				return result33;
			}
			if (_Trailer.Count > 0 && string.Equals(key, "Trailer", StringComparison.Ordinal))
			{
				bool result34 = (_flag1 & 4) != 0;
				Trailer = StringValues.Empty;
				return result34;
			}
			if (_Upgrade.Count > 0 && string.Equals(key, "Upgrade", StringComparison.Ordinal))
			{
				bool result35 = (_flag1 & 0x20) != 0;
				Upgrade = StringValues.Empty;
				return result35;
			}
			if (_Warning.Count > 0 && string.Equals(key, "Warning", StringComparison.Ordinal))
			{
				bool result36 = (_flag1 & 0x100) != 0;
				Warning = StringValues.Empty;
				return result36;
			}
			break;
		case 8:
			if (_IfMatch.Count > 0 && string.Equals(key, "If-Match", StringComparison.Ordinal))
			{
				bool result30 = (_flag0 & 0x200000) != 0;
				IfMatch = StringValues.Empty;
				return result30;
			}
			if (_IfRange.Count > 0 && string.Equals(key, "If-Range", StringComparison.Ordinal))
			{
				bool result31 = (_flag0 & 0x1000000) != 0;
				IfRange = StringValues.Empty;
				return result31;
			}
			break;
		case 9:
			if (_Translate.Count > 0 && string.Equals(key, "Translate", StringComparison.Ordinal))
			{
				bool result20 = (_flag1 & 0x10) != 0;
				Translate = StringValues.Empty;
				return result20;
			}
			break;
		case 10:
			if (_Connection.Count > 0 && string.Equals(key, "Connection", StringComparison.Ordinal))
			{
				bool result13 = (_flag0 & 0x80) != 0;
				Connection = StringValues.Empty;
				return result13;
			}
			if (_KeepAlive.Count > 0 && string.Equals(key, "Keep-Alive", StringComparison.Ordinal))
			{
				bool result14 = (_flag0 & 0x4000000) != 0;
				KeepAlive = StringValues.Empty;
				return result14;
			}
			if (_UserAgent.Count > 0 && string.Equals(key, "User-Agent", StringComparison.Ordinal))
			{
				bool result15 = (_flag1 & 0x40) != 0;
				UserAgent = StringValues.Empty;
				return result15;
			}
			break;
		case 11:
			if (_ContentMd5.Count > 0 && string.Equals(key, "Content-Md5", StringComparison.Ordinal))
			{
				bool result23 = (_flag0 & 0x1000) != 0;
				ContentMd5 = StringValues.Empty;
				return result23;
			}
			break;
		case 12:
			if (_ContentType.Count > 0 && string.Equals(key, "Content-Type", StringComparison.Ordinal))
			{
				bool result25 = (_flag0 & 0x4000) != 0;
				ContentType = StringValues.Empty;
				return result25;
			}
			if (_MaxForwards.Count > 0 && string.Equals(key, "Max-Forwards", StringComparison.Ordinal))
			{
				bool result26 = (_flag0 & 0x10000000) != 0;
				MaxForwards = StringValues.Empty;
				return result26;
			}
			break;
		case 13:
			if (_Authorization.Count > 0 && string.Equals(key, "Authorization", StringComparison.Ordinal))
			{
				bool result7 = (_flag0 & 0x20) != 0;
				Authorization = StringValues.Empty;
				return result7;
			}
			if (_CacheControl.Count > 0 && string.Equals(key, "Cache-Control", StringComparison.Ordinal))
			{
				bool result8 = (_flag0 & 0x40) != 0;
				CacheControl = StringValues.Empty;
				return result8;
			}
			if (_ContentRange.Count > 0 && string.Equals(key, "Content-Range", StringComparison.Ordinal))
			{
				bool result9 = (_flag0 & 0x2000) != 0;
				ContentRange = StringValues.Empty;
				return result9;
			}
			if (_IfNoneMatch.Count > 0 && string.Equals(key, "If-None-Match", StringComparison.Ordinal))
			{
				bool result10 = (_flag0 & 0x800000) != 0;
				IfNoneMatch = StringValues.Empty;
				return result10;
			}
			if (_LastModified.Count > 0 && string.Equals(key, "Last-Modified", StringComparison.Ordinal))
			{
				bool result11 = (_flag0 & 0x8000000) != 0;
				LastModified = StringValues.Empty;
				return result11;
			}
			break;
		case 14:
			if (_AcceptCharset.Count > 0 && string.Equals(key, "Accept-Charset", StringComparison.Ordinal))
			{
				bool result37 = (_flag0 & 2) != 0;
				AcceptCharset = StringValues.Empty;
				return result37;
			}
			if (_ContentLength.Count > 0 && string.Equals(key, "Content-Length", StringComparison.Ordinal))
			{
				bool result38 = (_flag0 & 0x400) != 0;
				ContentLength = StringValues.Empty;
				return result38;
			}
			break;
		case 15:
			if (_AcceptEncoding.Count > 0 && string.Equals(key, "Accept-Encoding", StringComparison.Ordinal))
			{
				bool result16 = (_flag0 & 4) != 0;
				AcceptEncoding = StringValues.Empty;
				return result16;
			}
			if (_AcceptLanguage.Count > 0 && string.Equals(key, "Accept-Language", StringComparison.Ordinal))
			{
				bool result17 = (_flag0 & 8) != 0;
				AcceptLanguage = StringValues.Empty;
				return result17;
			}
			break;
		case 16:
			if (_ContentEncoding.Count > 0 && string.Equals(key, "Content-Encoding", StringComparison.Ordinal))
			{
				bool result27 = (_flag0 & 0x100) != 0;
				ContentEncoding = StringValues.Empty;
				return result27;
			}
			if (_ContentLanguage.Count > 0 && string.Equals(key, "Content-Language", StringComparison.Ordinal))
			{
				bool result28 = (_flag0 & 0x200) != 0;
				ContentLanguage = StringValues.Empty;
				return result28;
			}
			if (_ContentLocation.Count > 0 && string.Equals(key, "Content-Location", StringComparison.Ordinal))
			{
				bool result29 = (_flag0 & 0x800) != 0;
				ContentLocation = StringValues.Empty;
				return result29;
			}
			break;
		case 17:
			if (_IfModifiedSince.Count > 0 && string.Equals(key, "If-Modified-Since", StringComparison.Ordinal))
			{
				bool result18 = (_flag0 & 0x400000) != 0;
				IfModifiedSince = StringValues.Empty;
				return result18;
			}
			if (_TransferEncoding.Count > 0 && string.Equals(key, "Transfer-Encoding", StringComparison.Ordinal))
			{
				bool result19 = (_flag1 & 8) != 0;
				TransferEncoding = StringValues.Empty;
				return result19;
			}
			break;
		case 19:
			if (_IfUnmodifiedSince.Count > 0 && string.Equals(key, "If-Unmodified-Since", StringComparison.Ordinal))
			{
				bool result = (_flag0 & 0x2000000) != 0;
				IfUnmodifiedSince = StringValues.Empty;
				return result;
			}
			if (_ProxyAuthorization.Count > 0 && string.Equals(key, "Proxy-Authorization", StringComparison.Ordinal))
			{
				bool result2 = (_flag0 & 0x40000000) != 0;
				ProxyAuthorization = StringValues.Empty;
				return result2;
			}
			break;
		}
		return false;
	}

	private IEnumerable<string> PropertiesKeys()
	{
		if (Accept.Count > 0)
		{
			yield return "Accept";
		}
		if (AcceptCharset.Count > 0)
		{
			yield return "Accept-Charset";
		}
		if (AcceptEncoding.Count > 0)
		{
			yield return "Accept-Encoding";
		}
		if (AcceptLanguage.Count > 0)
		{
			yield return "Accept-Language";
		}
		if (Allow.Count > 0)
		{
			yield return "Allow";
		}
		if (Authorization.Count > 0)
		{
			yield return "Authorization";
		}
		if (CacheControl.Count > 0)
		{
			yield return "Cache-Control";
		}
		if (Connection.Count > 0)
		{
			yield return "Connection";
		}
		if (ContentEncoding.Count > 0)
		{
			yield return "Content-Encoding";
		}
		if (ContentLanguage.Count > 0)
		{
			yield return "Content-Language";
		}
		if (ContentLength.Count > 0)
		{
			yield return "Content-Length";
		}
		if (ContentLocation.Count > 0)
		{
			yield return "Content-Location";
		}
		if (ContentMd5.Count > 0)
		{
			yield return "Content-Md5";
		}
		if (ContentRange.Count > 0)
		{
			yield return "Content-Range";
		}
		if (ContentType.Count > 0)
		{
			yield return "Content-Type";
		}
		if (Cookie.Count > 0)
		{
			yield return "Cookie";
		}
		if (Date.Count > 0)
		{
			yield return "Date";
		}
		if (Expect.Count > 0)
		{
			yield return "Expect";
		}
		if (Expires.Count > 0)
		{
			yield return "Expires";
		}
		if (From.Count > 0)
		{
			yield return "From";
		}
		if (Host.Count > 0)
		{
			yield return "Host";
		}
		if (IfMatch.Count > 0)
		{
			yield return "If-Match";
		}
		if (IfModifiedSince.Count > 0)
		{
			yield return "If-Modified-Since";
		}
		if (IfNoneMatch.Count > 0)
		{
			yield return "If-None-Match";
		}
		if (IfRange.Count > 0)
		{
			yield return "If-Range";
		}
		if (IfUnmodifiedSince.Count > 0)
		{
			yield return "If-Unmodified-Since";
		}
		if (KeepAlive.Count > 0)
		{
			yield return "Keep-Alive";
		}
		if (LastModified.Count > 0)
		{
			yield return "Last-Modified";
		}
		if (MaxForwards.Count > 0)
		{
			yield return "Max-Forwards";
		}
		if (Pragma.Count > 0)
		{
			yield return "Pragma";
		}
		if (ProxyAuthorization.Count > 0)
		{
			yield return "Proxy-Authorization";
		}
		if (Range.Count > 0)
		{
			yield return "Range";
		}
		if (Referer.Count > 0)
		{
			yield return "Referer";
		}
		if (Te.Count > 0)
		{
			yield return "Te";
		}
		if (Trailer.Count > 0)
		{
			yield return "Trailer";
		}
		if (TransferEncoding.Count > 0)
		{
			yield return "Transfer-Encoding";
		}
		if (Translate.Count > 0)
		{
			yield return "Translate";
		}
		if (Upgrade.Count > 0)
		{
			yield return "Upgrade";
		}
		if (UserAgent.Count > 0)
		{
			yield return "User-Agent";
		}
		if (Via.Count > 0)
		{
			yield return "Via";
		}
		if (Warning.Count > 0)
		{
			yield return "Warning";
		}
	}

	private IEnumerable<StringValues> PropertiesValues()
	{
		if (Accept.Count > 0)
		{
			yield return Accept;
		}
		if (AcceptCharset.Count > 0)
		{
			yield return AcceptCharset;
		}
		if (AcceptEncoding.Count > 0)
		{
			yield return AcceptEncoding;
		}
		if (AcceptLanguage.Count > 0)
		{
			yield return AcceptLanguage;
		}
		if (Allow.Count > 0)
		{
			yield return Allow;
		}
		if (Authorization.Count > 0)
		{
			yield return Authorization;
		}
		if (CacheControl.Count > 0)
		{
			yield return CacheControl;
		}
		if (Connection.Count > 0)
		{
			yield return Connection;
		}
		if (ContentEncoding.Count > 0)
		{
			yield return ContentEncoding;
		}
		if (ContentLanguage.Count > 0)
		{
			yield return ContentLanguage;
		}
		if (ContentLength.Count > 0)
		{
			yield return ContentLength;
		}
		if (ContentLocation.Count > 0)
		{
			yield return ContentLocation;
		}
		if (ContentMd5.Count > 0)
		{
			yield return ContentMd5;
		}
		if (ContentRange.Count > 0)
		{
			yield return ContentRange;
		}
		if (ContentType.Count > 0)
		{
			yield return ContentType;
		}
		if (Cookie.Count > 0)
		{
			yield return Cookie;
		}
		if (Date.Count > 0)
		{
			yield return Date;
		}
		if (Expect.Count > 0)
		{
			yield return Expect;
		}
		if (Expires.Count > 0)
		{
			yield return Expires;
		}
		if (From.Count > 0)
		{
			yield return From;
		}
		if (Host.Count > 0)
		{
			yield return Host;
		}
		if (IfMatch.Count > 0)
		{
			yield return IfMatch;
		}
		if (IfModifiedSince.Count > 0)
		{
			yield return IfModifiedSince;
		}
		if (IfNoneMatch.Count > 0)
		{
			yield return IfNoneMatch;
		}
		if (IfRange.Count > 0)
		{
			yield return IfRange;
		}
		if (IfUnmodifiedSince.Count > 0)
		{
			yield return IfUnmodifiedSince;
		}
		if (KeepAlive.Count > 0)
		{
			yield return KeepAlive;
		}
		if (LastModified.Count > 0)
		{
			yield return LastModified;
		}
		if (MaxForwards.Count > 0)
		{
			yield return MaxForwards;
		}
		if (Pragma.Count > 0)
		{
			yield return Pragma;
		}
		if (ProxyAuthorization.Count > 0)
		{
			yield return ProxyAuthorization;
		}
		if (Range.Count > 0)
		{
			yield return Range;
		}
		if (Referer.Count > 0)
		{
			yield return Referer;
		}
		if (Te.Count > 0)
		{
			yield return Te;
		}
		if (Trailer.Count > 0)
		{
			yield return Trailer;
		}
		if (TransferEncoding.Count > 0)
		{
			yield return TransferEncoding;
		}
		if (Translate.Count > 0)
		{
			yield return Translate;
		}
		if (Upgrade.Count > 0)
		{
			yield return Upgrade;
		}
		if (UserAgent.Count > 0)
		{
			yield return UserAgent;
		}
		if (Via.Count > 0)
		{
			yield return Via;
		}
		if (Warning.Count > 0)
		{
			yield return Warning;
		}
	}

	private IEnumerable<KeyValuePair<string, StringValues>> PropertiesEnumerable()
	{
		if (Accept.Count > 0)
		{
			yield return new KeyValuePair<string, StringValues>("Accept", Accept);
		}
		if (AcceptCharset.Count > 0)
		{
			yield return new KeyValuePair<string, StringValues>("Accept-Charset", AcceptCharset);
		}
		if (AcceptEncoding.Count > 0)
		{
			yield return new KeyValuePair<string, StringValues>("Accept-Encoding", AcceptEncoding);
		}
		if (AcceptLanguage.Count > 0)
		{
			yield return new KeyValuePair<string, StringValues>("Accept-Language", AcceptLanguage);
		}
		if (Allow.Count > 0)
		{
			yield return new KeyValuePair<string, StringValues>("Allow", Allow);
		}
		if (Authorization.Count > 0)
		{
			yield return new KeyValuePair<string, StringValues>("Authorization", Authorization);
		}
		if (CacheControl.Count > 0)
		{
			yield return new KeyValuePair<string, StringValues>("Cache-Control", CacheControl);
		}
		if (Connection.Count > 0)
		{
			yield return new KeyValuePair<string, StringValues>("Connection", Connection);
		}
		if (ContentEncoding.Count > 0)
		{
			yield return new KeyValuePair<string, StringValues>("Content-Encoding", ContentEncoding);
		}
		if (ContentLanguage.Count > 0)
		{
			yield return new KeyValuePair<string, StringValues>("Content-Language", ContentLanguage);
		}
		if (ContentLength.Count > 0)
		{
			yield return new KeyValuePair<string, StringValues>("Content-Length", ContentLength);
		}
		if (ContentLocation.Count > 0)
		{
			yield return new KeyValuePair<string, StringValues>("Content-Location", ContentLocation);
		}
		if (ContentMd5.Count > 0)
		{
			yield return new KeyValuePair<string, StringValues>("Content-Md5", ContentMd5);
		}
		if (ContentRange.Count > 0)
		{
			yield return new KeyValuePair<string, StringValues>("Content-Range", ContentRange);
		}
		if (ContentType.Count > 0)
		{
			yield return new KeyValuePair<string, StringValues>("Content-Type", ContentType);
		}
		if (Cookie.Count > 0)
		{
			yield return new KeyValuePair<string, StringValues>("Cookie", Cookie);
		}
		if (Date.Count > 0)
		{
			yield return new KeyValuePair<string, StringValues>("Date", Date);
		}
		if (Expect.Count > 0)
		{
			yield return new KeyValuePair<string, StringValues>("Expect", Expect);
		}
		if (Expires.Count > 0)
		{
			yield return new KeyValuePair<string, StringValues>("Expires", Expires);
		}
		if (From.Count > 0)
		{
			yield return new KeyValuePair<string, StringValues>("From", From);
		}
		if (Host.Count > 0)
		{
			yield return new KeyValuePair<string, StringValues>("Host", Host);
		}
		if (IfMatch.Count > 0)
		{
			yield return new KeyValuePair<string, StringValues>("If-Match", IfMatch);
		}
		if (IfModifiedSince.Count > 0)
		{
			yield return new KeyValuePair<string, StringValues>("If-Modified-Since", IfModifiedSince);
		}
		if (IfNoneMatch.Count > 0)
		{
			yield return new KeyValuePair<string, StringValues>("If-None-Match", IfNoneMatch);
		}
		if (IfRange.Count > 0)
		{
			yield return new KeyValuePair<string, StringValues>("If-Range", IfRange);
		}
		if (IfUnmodifiedSince.Count > 0)
		{
			yield return new KeyValuePair<string, StringValues>("If-Unmodified-Since", IfUnmodifiedSince);
		}
		if (KeepAlive.Count > 0)
		{
			yield return new KeyValuePair<string, StringValues>("Keep-Alive", KeepAlive);
		}
		if (LastModified.Count > 0)
		{
			yield return new KeyValuePair<string, StringValues>("Last-Modified", LastModified);
		}
		if (MaxForwards.Count > 0)
		{
			yield return new KeyValuePair<string, StringValues>("Max-Forwards", MaxForwards);
		}
		if (Pragma.Count > 0)
		{
			yield return new KeyValuePair<string, StringValues>("Pragma", Pragma);
		}
		if (ProxyAuthorization.Count > 0)
		{
			yield return new KeyValuePair<string, StringValues>("Proxy-Authorization", ProxyAuthorization);
		}
		if (Range.Count > 0)
		{
			yield return new KeyValuePair<string, StringValues>("Range", Range);
		}
		if (Referer.Count > 0)
		{
			yield return new KeyValuePair<string, StringValues>("Referer", Referer);
		}
		if (Te.Count > 0)
		{
			yield return new KeyValuePair<string, StringValues>("Te", Te);
		}
		if (Trailer.Count > 0)
		{
			yield return new KeyValuePair<string, StringValues>("Trailer", Trailer);
		}
		if (TransferEncoding.Count > 0)
		{
			yield return new KeyValuePair<string, StringValues>("Transfer-Encoding", TransferEncoding);
		}
		if (Translate.Count > 0)
		{
			yield return new KeyValuePair<string, StringValues>("Translate", Translate);
		}
		if (Upgrade.Count > 0)
		{
			yield return new KeyValuePair<string, StringValues>("Upgrade", Upgrade);
		}
		if (UserAgent.Count > 0)
		{
			yield return new KeyValuePair<string, StringValues>("User-Agent", UserAgent);
		}
		if (Via.Count > 0)
		{
			yield return new KeyValuePair<string, StringValues>("Via", Via);
		}
		if (Warning.Count > 0)
		{
			yield return new KeyValuePair<string, StringValues>("Warning", Warning);
		}
	}
}
