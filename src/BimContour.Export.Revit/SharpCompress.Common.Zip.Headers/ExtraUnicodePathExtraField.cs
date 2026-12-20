using System;
using System.Text;

namespace SharpCompress.Common.Zip.Headers;

internal class ExtraUnicodePathExtraField : ExtraData
{
	internal byte Version => DataBytes[0];

	internal byte[] NameCrc32
	{
		get
		{
			byte[] array = new byte[4];
			Buffer.BlockCopy(DataBytes, 1, array, 0, 4);
			return array;
		}
	}

	internal string UnicodeName
	{
		get
		{
			int count = Length - 5;
			return Encoding.UTF8.GetString(DataBytes, 5, count);
		}
	}
}
