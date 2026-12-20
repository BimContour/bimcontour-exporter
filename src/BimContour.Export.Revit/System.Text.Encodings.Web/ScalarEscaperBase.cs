namespace System.Text.Encodings.Web;

internal abstract class ScalarEscaperBase
{
	internal abstract int EncodeUtf16(_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ERune value, Span<char> destination);

	internal abstract int EncodeUtf8(_003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ERune value, Span<byte> destination);
}
