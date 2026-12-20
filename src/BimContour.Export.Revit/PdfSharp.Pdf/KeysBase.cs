using System;

namespace PdfSharp.Pdf;

internal class KeysBase
{
	internal static DictionaryMeta CreateMeta(Type type)
	{
		return new DictionaryMeta(type);
	}

	internal static DictionaryMeta CreateMeta(Type type, KeyType defaultContentKeyType, Type defaultContentType)
	{
		return new DictionaryMeta(type, defaultContentKeyType, defaultContentType);
	}
}
