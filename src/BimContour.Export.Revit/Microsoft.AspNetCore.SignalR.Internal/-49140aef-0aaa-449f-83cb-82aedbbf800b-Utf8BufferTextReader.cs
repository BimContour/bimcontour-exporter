using System;
using System.Buffers;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace Microsoft.AspNetCore.SignalR.Internal;

internal sealed class _003C49140aef_002D0aaa_002D449f_002D83cb_002D82aedbbf800b_003EUtf8BufferTextReader : TextReader
{
	private readonly Decoder _decoder;

	private ReadOnlySequence<byte> _utf8Buffer;

	[ThreadStatic]
	private static _003C49140aef_002D0aaa_002D449f_002D83cb_002D82aedbbf800b_003EUtf8BufferTextReader _cachedInstance;

	public _003C49140aef_002D0aaa_002D449f_002D83cb_002D82aedbbf800b_003EUtf8BufferTextReader()
	{
		_decoder = Encoding.UTF8.GetDecoder();
	}

	public static _003C49140aef_002D0aaa_002D449f_002D83cb_002D82aedbbf800b_003EUtf8BufferTextReader Get(in ReadOnlySequence<byte> utf8Buffer)
	{
		_003C49140aef_002D0aaa_002D449f_002D83cb_002D82aedbbf800b_003EUtf8BufferTextReader obj = _cachedInstance;
		if (obj == null)
		{
			obj = new _003C49140aef_002D0aaa_002D449f_002D83cb_002D82aedbbf800b_003EUtf8BufferTextReader();
		}
		_cachedInstance = null;
		obj.SetBuffer(in utf8Buffer);
		return obj;
	}

	public static void Return(_003C49140aef_002D0aaa_002D449f_002D83cb_002D82aedbbf800b_003EUtf8BufferTextReader reader)
	{
		_cachedInstance = reader;
	}

	public void SetBuffer(in ReadOnlySequence<byte> utf8Buffer)
	{
		_utf8Buffer = utf8Buffer;
		_decoder.Reset();
	}

	public unsafe override int Read(char[] buffer, int index, int count)
	{
		if (_utf8Buffer.IsEmpty)
		{
			return 0;
		}
		ReadOnlySpan<byte> span = _utf8Buffer.First.Span;
		int bytesUsed = 0;
		int charsUsed = 0;
		fixed (char* chars = &buffer[index])
		{
			fixed (byte* reference = &MemoryMarshal.GetReference(span))
			{
				_decoder.Convert(reference, span.Length, chars, count, flush: false, out bytesUsed, out charsUsed, out var _);
			}
		}
		_utf8Buffer = _utf8Buffer.Slice(bytesUsed);
		return charsUsed;
	}
}
