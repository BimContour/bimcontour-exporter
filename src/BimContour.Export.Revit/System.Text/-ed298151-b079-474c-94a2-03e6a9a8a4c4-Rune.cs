using System.Buffers;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text.Unicode;

namespace System.Text;

[DebuggerDisplay("{DebuggerDisplay,nq}")]
internal readonly struct _003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ERune : IComparable, IComparable<_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ERune>, IEquatable<_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ERune>
{
	internal const int MaxUtf16CharsPerRune = 2;

	internal const int MaxUtf8BytesPerRune = 4;

	private const char HighSurrogateStart = '\ud800';

	private const char LowSurrogateStart = '\udc00';

	private const int HighSurrogateRange = 1023;

	private const byte IsWhiteSpaceFlag = 128;

	private const byte IsLetterOrDigitFlag = 64;

	private const byte UnicodeCategoryMask = 31;

	private readonly uint _value;

	private static ReadOnlySpan<byte> AsciiCharInfo => new byte[128]
	{
		14, 14, 14, 14, 14, 14, 14, 14, 14, 142,
		142, 142, 142, 142, 14, 14, 14, 14, 14, 14,
		14, 14, 14, 14, 14, 14, 14, 14, 14, 14,
		14, 14, 139, 24, 24, 24, 26, 24, 24, 24,
		20, 21, 24, 25, 24, 19, 24, 24, 72, 72,
		72, 72, 72, 72, 72, 72, 72, 72, 24, 24,
		25, 25, 25, 24, 24, 64, 64, 64, 64, 64,
		64, 64, 64, 64, 64, 64, 64, 64, 64, 64,
		64, 64, 64, 64, 64, 64, 64, 64, 64, 64,
		64, 20, 24, 21, 27, 18, 27, 65, 65, 65,
		65, 65, 65, 65, 65, 65, 65, 65, 65, 65,
		65, 65, 65, 65, 65, 65, 65, 65, 65, 65,
		65, 65, 65, 20, 25, 21, 25, 14
	};

	private string DebuggerDisplay => FormattableString.Invariant(FormattableStringFactory.Create("U+{0:X4} '{1}'", _value, IsValid(_value) ? ToString() : "\ufffd"));

	public bool IsAscii => _003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EUnicodeUtility.IsAsciiCodePoint(_value);

	public bool IsBmp => _003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EUnicodeUtility.IsBmpCodePoint(_value);

	public int Plane => _003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EUnicodeUtility.GetPlane(_value);

	public static _003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ERune ReplacementChar => UnsafeCreate(65533u);

	public int Utf16SequenceLength => _003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EUnicodeUtility.GetUtf16SequenceLength(_value);

	public int Utf8SequenceLength => _003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EUnicodeUtility.GetUtf8SequenceLength(_value);

	public int Value => (int)_value;

	public _003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ERune(char ch)
	{
		if (_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EUnicodeUtility.IsSurrogateCodePoint(ch))
		{
			_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EThrowHelper.ThrowArgumentOutOfRangeException(_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EExceptionArgument.ch);
		}
		_value = ch;
	}

	public _003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ERune(char highSurrogate, char lowSurrogate)
		: this((uint)char.ConvertToUtf32(highSurrogate, lowSurrogate), _: false)
	{
	}

	public _003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ERune(int value)
		: this((uint)value)
	{
	}

	[CLSCompliant(false)]
	public _003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ERune(uint value)
	{
		if (!_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EUnicodeUtility.IsValidUnicodeScalar(value))
		{
			_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EThrowHelper.ThrowArgumentOutOfRangeException(_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EExceptionArgument.value);
		}
		_value = value;
	}

	private _003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ERune(uint scalarValue, bool _)
	{
		_value = scalarValue;
	}

	public static bool operator ==(_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ERune left, _003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ERune right)
	{
		return left._value == right._value;
	}

	public static bool operator !=(_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ERune left, _003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ERune right)
	{
		return left._value != right._value;
	}

	public static bool operator <(_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ERune left, _003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ERune right)
	{
		return left._value < right._value;
	}

	public static bool operator <=(_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ERune left, _003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ERune right)
	{
		return left._value <= right._value;
	}

	public static bool operator >(_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ERune left, _003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ERune right)
	{
		return left._value > right._value;
	}

	public static bool operator >=(_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ERune left, _003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ERune right)
	{
		return left._value >= right._value;
	}

	public static explicit operator _003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ERune(char ch)
	{
		return new _003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ERune(ch);
	}

	[CLSCompliant(false)]
	public static explicit operator _003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ERune(uint value)
	{
		return new _003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ERune(value);
	}

	public static explicit operator _003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ERune(int value)
	{
		return new _003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ERune(value);
	}

	private static _003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ERune ChangeCaseCultureAware(_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ERune rune, CultureInfo culture, bool toUpper)
	{
		Span<char> span = stackalloc char[2];
		Span<char> destination = stackalloc char[2];
		int length = rune.EncodeToUtf16(span);
		span = span.Slice(0, length);
		destination = destination.Slice(0, length);
		if (toUpper)
		{
			span.ToUpper(destination, culture);
		}
		else
		{
			span.ToLower(destination, culture);
		}
		if (rune.IsBmp)
		{
			return UnsafeCreate(destination[0]);
		}
		return UnsafeCreate(_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EUnicodeUtility.GetScalarFromUtf16SurrogatePair(destination[0], destination[1]));
	}

	public int CompareTo(_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ERune other)
	{
		return Value - other.Value;
	}

	public static OperationStatus DecodeFromUtf16(ReadOnlySpan<char> source, out _003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ERune result, out int charsConsumed)
	{
		if (!source.IsEmpty)
		{
			char c = source[0];
			if (TryCreate(c, out result))
			{
				charsConsumed = 1;
				return OperationStatus.Done;
			}
			if (source.Length > 1)
			{
				char lowSurrogate = source[1];
				if (TryCreate(c, lowSurrogate, out result))
				{
					charsConsumed = 2;
					return OperationStatus.Done;
				}
			}
			else if (char.IsHighSurrogate(c))
			{
				goto IL_004c;
			}
			charsConsumed = 1;
			result = ReplacementChar;
			return OperationStatus.InvalidData;
		}
		goto IL_004c;
		IL_004c:
		charsConsumed = source.Length;
		result = ReplacementChar;
		return OperationStatus.NeedMoreData;
	}

	public static OperationStatus DecodeFromUtf8(ReadOnlySpan<byte> source, out _003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ERune result, out int bytesConsumed)
	{
		int num = 0;
		if (source.IsEmpty)
		{
			goto IL_0153;
		}
		uint num2 = source[0];
		if (_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EUnicodeUtility.IsAsciiCodePoint(num2))
		{
			bytesConsumed = 1;
			result = UnsafeCreate(num2);
			return OperationStatus.Done;
		}
		num = 1;
		if (_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EUnicodeUtility.IsInRangeInclusive(num2, 194u, 244u))
		{
			num2 = num2 - 194 << 6;
			if (source.Length <= 1)
			{
				goto IL_0153;
			}
			int num3 = (sbyte)source[1];
			if (num3 < -64)
			{
				num2 += (uint)num3;
				num2 += 128;
				num2 += 128;
				if (num2 < 2048)
				{
					goto IL_0140;
				}
				if (_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EUnicodeUtility.IsInRangeInclusive(num2, 2080u, 3343u) && !_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EUnicodeUtility.IsInRangeInclusive(num2, 2912u, 2943u) && !_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EUnicodeUtility.IsInRangeInclusive(num2, 3072u, 3087u))
				{
					num = 2;
					if (source.Length <= 2)
					{
						goto IL_0153;
					}
					num3 = (sbyte)source[2];
					if (num3 < -64)
					{
						num2 <<= 6;
						num2 += (uint)num3;
						num2 += 128;
						num2 -= 131072;
						if (num2 > 65535)
						{
							num = 3;
							if (source.Length <= 3)
							{
								goto IL_0153;
							}
							num3 = (sbyte)source[3];
							if (num3 >= -64)
							{
								goto IL_0163;
							}
							num2 <<= 6;
							num2 += (uint)num3;
							num2 += 128;
							num2 -= 4194304;
						}
						goto IL_0140;
					}
				}
			}
		}
		goto IL_0163;
		IL_0153:
		bytesConsumed = num;
		result = ReplacementChar;
		return OperationStatus.NeedMoreData;
		IL_0140:
		bytesConsumed = num + 1;
		result = UnsafeCreate(num2);
		return OperationStatus.Done;
		IL_0163:
		bytesConsumed = num;
		result = ReplacementChar;
		return OperationStatus.InvalidData;
	}

	public static OperationStatus DecodeLastFromUtf16(ReadOnlySpan<char> source, out _003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ERune result, out int charsConsumed)
	{
		int num = source.Length - 1;
		if ((uint)num < (uint)source.Length)
		{
			char c = source[num];
			if (TryCreate(c, out result))
			{
				charsConsumed = 1;
				return OperationStatus.Done;
			}
			if (char.IsLowSurrogate(c))
			{
				num--;
				if ((uint)num < (uint)source.Length && TryCreate(source[num], c, out result))
				{
					charsConsumed = 2;
					return OperationStatus.Done;
				}
				charsConsumed = 1;
				result = ReplacementChar;
				return OperationStatus.InvalidData;
			}
		}
		charsConsumed = -source.Length >>> 31;
		result = ReplacementChar;
		return OperationStatus.NeedMoreData;
	}

	public static OperationStatus DecodeLastFromUtf8(ReadOnlySpan<byte> source, out _003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ERune value, out int bytesConsumed)
	{
		int num = source.Length - 1;
		if ((uint)num < (uint)source.Length)
		{
			uint num2 = source[num];
			if (_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EUnicodeUtility.IsAsciiCodePoint(num2))
			{
				bytesConsumed = 1;
				value = UnsafeCreate(num2);
				return OperationStatus.Done;
			}
			if (((byte)num2 & 0x40) != 0)
			{
				return DecodeFromUtf8(source.Slice(num), out value, out bytesConsumed);
			}
			int num3 = 3;
			OperationStatus result;
			_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ERune result2;
			int bytesConsumed2;
			while (true)
			{
				if (num3 > 0)
				{
					num--;
					if ((uint)num < (uint)source.Length)
					{
						if ((sbyte)source[num] < -64)
						{
							num3--;
							continue;
						}
						source = source.Slice(num);
						result = DecodeFromUtf8(source, out result2, out bytesConsumed2);
						if (bytesConsumed2 == source.Length)
						{
							break;
						}
					}
				}
				value = ReplacementChar;
				bytesConsumed = 1;
				return OperationStatus.InvalidData;
			}
			bytesConsumed = bytesConsumed2;
			value = result2;
			return result;
		}
		value = ReplacementChar;
		bytesConsumed = 0;
		return OperationStatus.NeedMoreData;
	}

	public int EncodeToUtf16(Span<char> destination)
	{
		if (!TryEncodeToUtf16(destination, out var charsWritten))
		{
			_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EThrowHelper.ThrowArgumentException_DestinationTooShort();
		}
		return charsWritten;
	}

	public int EncodeToUtf8(Span<byte> destination)
	{
		if (!TryEncodeToUtf8(destination, out var bytesWritten))
		{
			_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EThrowHelper.ThrowArgumentException_DestinationTooShort();
		}
		return bytesWritten;
	}

	public override bool Equals([_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ENotNullWhen(true)] object obj)
	{
		if (obj is _003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ERune other)
		{
			return Equals(other);
		}
		return false;
	}

	public bool Equals(_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ERune other)
	{
		return this == other;
	}

	public override int GetHashCode()
	{
		return Value;
	}

	public static bool IsValid(int value)
	{
		return IsValid((uint)value);
	}

	[CLSCompliant(false)]
	public static bool IsValid(uint value)
	{
		return _003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EUnicodeUtility.IsValidUnicodeScalar(value);
	}

	internal static int ReadFirstRuneFromUtf16Buffer(ReadOnlySpan<char> input)
	{
		if (input.IsEmpty)
		{
			return -1;
		}
		uint num = input[0];
		if (_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EUnicodeUtility.IsSurrogateCodePoint(num))
		{
			if (!_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EUnicodeUtility.IsHighSurrogateCodePoint(num))
			{
				return -1;
			}
			if (input.Length <= 1)
			{
				return -1;
			}
			uint num2 = input[1];
			if (!_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EUnicodeUtility.IsLowSurrogateCodePoint(num2))
			{
				return -1;
			}
			num = _003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EUnicodeUtility.GetScalarFromUtf16SurrogatePair(num, num2);
		}
		return (int)num;
	}

	public override string ToString()
	{
		if (IsBmp)
		{
			return ((char)_value).ToString();
		}
		Span<char> span = stackalloc char[2];
		_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EUnicodeUtility.GetUtf16SurrogatesFromSupplementaryPlaneScalar(_value, out span[0], out span[1]);
		return span.ToString();
	}

	public static bool TryCreate(char ch, out _003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ERune result)
	{
		if (!_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EUnicodeUtility.IsSurrogateCodePoint(ch))
		{
			result = UnsafeCreate(ch);
			return true;
		}
		result = default;
		return false;
	}

	public static bool TryCreate(char highSurrogate, char lowSurrogate, out _003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ERune result)
	{
		uint num = (uint)(highSurrogate - 55296);
		uint num2 = (uint)(lowSurrogate - 56320);
		if ((num | num2) <= 1023)
		{
			result = UnsafeCreate((uint)((int)(num << 10) + (lowSurrogate - 56320) + 65536));
			return true;
		}
		result = default;
		return false;
	}

	public static bool TryCreate(int value, out _003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ERune result)
	{
		return TryCreate((uint)value, out result);
	}

	[CLSCompliant(false)]
	public static bool TryCreate(uint value, out _003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ERune result)
	{
		if (_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EUnicodeUtility.IsValidUnicodeScalar(value))
		{
			result = UnsafeCreate(value);
			return true;
		}
		result = default;
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public bool TryEncodeToUtf16(Span<char> destination, out int charsWritten)
	{
		return TryEncodeToUtf16(this, destination, out charsWritten);
	}

	private static bool TryEncodeToUtf16(_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ERune value, Span<char> destination, out int charsWritten)
	{
		if (!destination.IsEmpty)
		{
			if (value.IsBmp)
			{
				destination[0] = (char)value._value;
				charsWritten = 1;
				return true;
			}
			if (destination.Length > 1)
			{
				_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EUnicodeUtility.GetUtf16SurrogatesFromSupplementaryPlaneScalar(value._value, out destination[0], out destination[1]);
				charsWritten = 2;
				return true;
			}
		}
		charsWritten = 0;
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public bool TryEncodeToUtf8(Span<byte> destination, out int bytesWritten)
	{
		return TryEncodeToUtf8(this, destination, out bytesWritten);
	}

	private static bool TryEncodeToUtf8(_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ERune value, Span<byte> destination, out int bytesWritten)
	{
		if (!destination.IsEmpty)
		{
			if (value.IsAscii)
			{
				destination[0] = (byte)value._value;
				bytesWritten = 1;
				return true;
			}
			if (destination.Length > 1)
			{
				if ((long)value.Value <= 2047L)
				{
					destination[0] = (byte)(value._value + 12288 >> 6);
					destination[1] = (byte)((value._value & 0x3F) + 128);
					bytesWritten = 2;
					return true;
				}
				if (destination.Length > 2)
				{
					if ((long)value.Value <= 65535L)
					{
						destination[0] = (byte)(value._value + 917504 >> 12);
						destination[1] = (byte)(((value._value & 0xFC0) >> 6) + 128);
						destination[2] = (byte)((value._value & 0x3F) + 128);
						bytesWritten = 3;
						return true;
					}
					if (destination.Length > 3)
					{
						destination[0] = (byte)(value._value + 62914560 >> 18);
						destination[1] = (byte)(((value._value & 0x3F000) >> 12) + 128);
						destination[2] = (byte)(((value._value & 0xFC0) >> 6) + 128);
						destination[3] = (byte)((value._value & 0x3F) + 128);
						bytesWritten = 4;
						return true;
					}
				}
			}
		}
		bytesWritten = 0;
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static _003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ERune UnsafeCreate(uint scalarValue)
	{
		return new _003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ERune(scalarValue, _: false);
	}

	public static double GetNumericValue(_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ERune value)
	{
		if (value.IsAscii)
		{
			uint num = value._value - 48;
			if (num > 9)
			{
				return -1.0;
			}
			return num;
		}
		if (value.IsBmp)
		{
			return CharUnicodeInfo.GetNumericValue((char)value._value);
		}
		return CharUnicodeInfo.GetNumericValue(value.ToString(), 0);
	}

	public static UnicodeCategory GetUnicodeCategory(_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ERune value)
	{
		if (value.IsAscii)
		{
			return (UnicodeCategory)(AsciiCharInfo[value.Value] & 0x1F);
		}
		return GetUnicodeCategoryNonAscii(value);
	}

	private static UnicodeCategory GetUnicodeCategoryNonAscii(_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ERune value)
	{
		if (value.IsBmp)
		{
			return CharUnicodeInfo.GetUnicodeCategory((char)value._value);
		}
		return CharUnicodeInfo.GetUnicodeCategory(value.ToString(), 0);
	}

	private static bool IsCategoryLetter(UnicodeCategory category)
	{
		return _003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EUnicodeUtility.IsInRangeInclusive((uint)category, 0u, 4u);
	}

	private static bool IsCategoryLetterOrDecimalDigit(UnicodeCategory category)
	{
		if (!_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EUnicodeUtility.IsInRangeInclusive((uint)category, 0u, 4u))
		{
			return category == UnicodeCategory.DecimalDigitNumber;
		}
		return true;
	}

	private static bool IsCategoryNumber(UnicodeCategory category)
	{
		return _003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EUnicodeUtility.IsInRangeInclusive((uint)category, 8u, 10u);
	}

	private static bool IsCategoryPunctuation(UnicodeCategory category)
	{
		return _003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EUnicodeUtility.IsInRangeInclusive((uint)category, 18u, 24u);
	}

	private static bool IsCategorySeparator(UnicodeCategory category)
	{
		return _003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EUnicodeUtility.IsInRangeInclusive((uint)category, 11u, 13u);
	}

	private static bool IsCategorySymbol(UnicodeCategory category)
	{
		return _003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EUnicodeUtility.IsInRangeInclusive((uint)category, 25u, 28u);
	}

	public static bool IsControl(_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ERune value)
	{
		return ((value._value + 1) & 0xFFFFFF7Fu) <= 32;
	}

	public static bool IsDigit(_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ERune value)
	{
		if (value.IsAscii)
		{
			return _003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EUnicodeUtility.IsInRangeInclusive(value._value, 48u, 57u);
		}
		return GetUnicodeCategoryNonAscii(value) == UnicodeCategory.DecimalDigitNumber;
	}

	public static bool IsLetter(_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ERune value)
	{
		if (value.IsAscii)
		{
			return ((value._value - 65) & 0xFFFFFFDFu) <= 25;
		}
		return IsCategoryLetter(GetUnicodeCategoryNonAscii(value));
	}

	public static bool IsLetterOrDigit(_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ERune value)
	{
		if (value.IsAscii)
		{
			return (AsciiCharInfo[value.Value] & 0x40) != 0;
		}
		return IsCategoryLetterOrDecimalDigit(GetUnicodeCategoryNonAscii(value));
	}

	public static bool IsLower(_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ERune value)
	{
		if (value.IsAscii)
		{
			return _003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EUnicodeUtility.IsInRangeInclusive(value._value, 97u, 122u);
		}
		return GetUnicodeCategoryNonAscii(value) == UnicodeCategory.LowercaseLetter;
	}

	public static bool IsNumber(_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ERune value)
	{
		if (value.IsAscii)
		{
			return _003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EUnicodeUtility.IsInRangeInclusive(value._value, 48u, 57u);
		}
		return IsCategoryNumber(GetUnicodeCategoryNonAscii(value));
	}

	public static bool IsPunctuation(_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ERune value)
	{
		return IsCategoryPunctuation(GetUnicodeCategory(value));
	}

	public static bool IsSeparator(_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ERune value)
	{
		return IsCategorySeparator(GetUnicodeCategory(value));
	}

	public static bool IsSymbol(_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ERune value)
	{
		return IsCategorySymbol(GetUnicodeCategory(value));
	}

	public static bool IsUpper(_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ERune value)
	{
		if (value.IsAscii)
		{
			return _003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EUnicodeUtility.IsInRangeInclusive(value._value, 65u, 90u);
		}
		return GetUnicodeCategoryNonAscii(value) == UnicodeCategory.UppercaseLetter;
	}

	public static bool IsWhiteSpace(_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ERune value)
	{
		if (value.IsAscii)
		{
			return (AsciiCharInfo[value.Value] & 0x80) != 0;
		}
		if (value.IsBmp)
		{
			return char.IsWhiteSpace((char)value._value);
		}
		return false;
	}

	public static _003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ERune ToLower(_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ERune value, CultureInfo culture)
	{
		if (culture == null)
		{
			_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EThrowHelper.ThrowArgumentNullException(_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EExceptionArgument.culture);
		}
		return ChangeCaseCultureAware(value, culture, toUpper: false);
	}

	public static _003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ERune ToLowerInvariant(_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ERune value)
	{
		if (value.IsAscii)
		{
			return UnsafeCreate(_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EUtf16Utility.ConvertAllAsciiCharsInUInt32ToLowercase(value._value));
		}
		return ChangeCaseCultureAware(value, CultureInfo.InvariantCulture, toUpper: false);
	}

	public static _003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ERune ToUpper(_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ERune value, CultureInfo culture)
	{
		if (culture == null)
		{
			_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EThrowHelper.ThrowArgumentNullException(_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EExceptionArgument.culture);
		}
		return ChangeCaseCultureAware(value, culture, toUpper: true);
	}

	public static _003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ERune ToUpperInvariant(_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ERune value)
	{
		if (value.IsAscii)
		{
			return UnsafeCreate(_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EUtf16Utility.ConvertAllAsciiCharsInUInt32ToUppercase(value._value));
		}
		return ChangeCaseCultureAware(value, CultureInfo.InvariantCulture, toUpper: true);
	}

	int IComparable.CompareTo(object obj)
	{
		if (obj == null)
		{
			return 1;
		}
		if (obj is _003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ERune other)
		{
			return CompareTo(other);
		}
		throw new ArgumentException();
	}
}
