using System;
using System.Buffers;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace Microsoft.AspNetCore.Internal;

internal sealed class _003C49140aef_002D0aaa_002D449f_002D83cb_002D82aedbbf800b_003EUtf8BufferTextWriter : TextWriter
{
	private static readonly UTF8Encoding _utf8NoBom = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);

	private const int MaximumBytesPerUtf8Char = 4;

	[ThreadStatic]
	private static _003C49140aef_002D0aaa_002D449f_002D83cb_002D82aedbbf800b_003EUtf8BufferTextWriter _cachedInstance;

	private readonly Encoder _encoder;

	private IBufferWriter<byte> _bufferWriter;

	private Memory<byte> _memory;

	private int _memoryUsed;

	public override Encoding Encoding => _utf8NoBom;

	public _003C49140aef_002D0aaa_002D449f_002D83cb_002D82aedbbf800b_003EUtf8BufferTextWriter()
	{
		_encoder = _utf8NoBom.GetEncoder();
	}

	public static _003C49140aef_002D0aaa_002D449f_002D83cb_002D82aedbbf800b_003EUtf8BufferTextWriter Get(IBufferWriter<byte> bufferWriter)
	{
		_003C49140aef_002D0aaa_002D449f_002D83cb_002D82aedbbf800b_003EUtf8BufferTextWriter obj = _cachedInstance;
		if (obj == null)
		{
			obj = new _003C49140aef_002D0aaa_002D449f_002D83cb_002D82aedbbf800b_003EUtf8BufferTextWriter();
		}
		_cachedInstance = null;
		obj.SetWriter(bufferWriter);
		return obj;
	}

	public static void Return(_003C49140aef_002D0aaa_002D449f_002D83cb_002D82aedbbf800b_003EUtf8BufferTextWriter writer)
	{
		_cachedInstance = writer;
		writer._encoder.Reset();
		writer._memory = Memory<byte>.Empty;
		writer._memoryUsed = 0;
		writer._bufferWriter = null;
	}

	public void SetWriter(IBufferWriter<byte> bufferWriter)
	{
		_bufferWriter = bufferWriter;
	}

	public override void Write(char[] buffer, int index, int count)
	{
		WriteInternal(MemoryExtensions.AsSpan(buffer, index, count));
	}

	public override void Write(char[]? buffer)
	{
		if (buffer != null)
		{
			WriteInternal(buffer);
		}
	}

	public override void Write(char value)
	{
		if (value <= '\u007f')
		{
			EnsureBuffer();
			_memory.Span[_memoryUsed] = (byte)value;
			_memoryUsed++;
		}
		else
		{
			WriteMultiByteChar(value);
		}
	}

	private unsafe void WriteMultiByteChar(char value)
	{
		Span<byte> buffer = GetBuffer();
		int bytesUsed = 0;
		int charsUsed = 0;
		fixed (byte* reference = &MemoryMarshal.GetReference(buffer))
		{
			_encoder.Convert(&value, 1, reference, buffer.Length, flush: false, out charsUsed, out bytesUsed, out var _);
		}
		_memoryUsed += bytesUsed;
	}

	public override void Write(string? value)
	{
		if (value != null)
		{
			WriteInternal(value);
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private Span<byte> GetBuffer()
	{
		EnsureBuffer();
		return _memory.Span.Slice(_memoryUsed, _memory.Length - _memoryUsed);
	}

	private void EnsureBuffer()
	{
		if (_memory.Length - _memoryUsed < 4)
		{
			if (_memoryUsed > 0)
			{
				_bufferWriter.Advance(_memoryUsed);
			}
			_memory = _bufferWriter.GetMemory(4);
			_memoryUsed = 0;
		}
	}

	private unsafe void WriteInternal(ReadOnlySpan<char> buffer)
	{
		while (buffer.Length > 0)
		{
			Span<byte> buffer2 = GetBuffer();
			int bytesUsed = 0;
			int charsUsed = 0;
			fixed (char* reference = &MemoryMarshal.GetReference(buffer))
			{
				fixed (byte* reference2 = &MemoryMarshal.GetReference(buffer2))
				{
					_encoder.Convert(reference, buffer.Length, reference2, buffer2.Length, flush: false, out charsUsed, out bytesUsed, out var _);
				}
			}
			buffer = buffer.Slice(charsUsed);
			_memoryUsed += bytesUsed;
		}
	}

	public override void Flush()
	{
		if (_memoryUsed > 0)
		{
			_bufferWriter.Advance(_memoryUsed);
			_memory = _memory.Slice(_memoryUsed, _memory.Length - _memoryUsed);
			_memoryUsed = 0;
		}
	}

	protected override void Dispose(bool disposing)
	{
		base.Dispose(disposing);
		if (disposing)
		{
			Flush();
		}
	}
}
