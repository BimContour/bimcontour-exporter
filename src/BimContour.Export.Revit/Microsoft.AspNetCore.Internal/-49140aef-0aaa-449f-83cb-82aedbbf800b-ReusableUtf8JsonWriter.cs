using System;
using System.Buffers;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace Microsoft.AspNetCore.Internal;

internal sealed class _003C49140aef_002D0aaa_002D449f_002D83cb_002D82aedbbf800b_003EReusableUtf8JsonWriter
{
	[ThreadStatic]
	private static _003C49140aef_002D0aaa_002D449f_002D83cb_002D82aedbbf800b_003EReusableUtf8JsonWriter _cachedInstance;

	private readonly Utf8JsonWriter _writer;

	public _003C49140aef_002D0aaa_002D449f_002D83cb_002D82aedbbf800b_003EReusableUtf8JsonWriter(IBufferWriter<byte> stream)
	{
		_writer = new Utf8JsonWriter(stream, new JsonWriterOptions
		{
			SkipValidation = true,
			Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
		});
	}

	public static _003C49140aef_002D0aaa_002D449f_002D83cb_002D82aedbbf800b_003EReusableUtf8JsonWriter Get(IBufferWriter<byte> stream)
	{
		_003C49140aef_002D0aaa_002D449f_002D83cb_002D82aedbbf800b_003EReusableUtf8JsonWriter obj = _cachedInstance;
		if (obj == null)
		{
			obj = new _003C49140aef_002D0aaa_002D449f_002D83cb_002D82aedbbf800b_003EReusableUtf8JsonWriter(stream);
		}
		_cachedInstance = null;
		obj._writer.Reset(stream);
		return obj;
	}

	public static void Return(_003C49140aef_002D0aaa_002D449f_002D83cb_002D82aedbbf800b_003EReusableUtf8JsonWriter writer)
	{
		_cachedInstance = writer;
		writer._writer.Reset();
	}

	public Utf8JsonWriter GetJsonWriter()
	{
		return _writer;
	}
}
