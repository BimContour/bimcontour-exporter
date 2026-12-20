using System;
using System.IO;
using System.Reflection;

namespace PdfSharp.Quality;

internal static class FontHelper
{
	public static byte[] LoadFontData(string name)
	{
		Assembly assembly = typeof(FontHelper).GetTypeInfo().Assembly;
		return LoadFontData(name, assembly);
	}

	public static byte[] LoadFontData(string name, Assembly assembly)
	{
		using Stream stream = assembly.GetManifestResourceStream(name) ?? throw new ArgumentException("No resource stream '" + name + "' exists.");
		int num = (int)stream.Length;
		byte[] array = new byte[num];
		if (stream.Read(array, 0, num) != num)
		{
			throw new InvalidOperationException("Error while reading resource string.");
		}
		return array;
	}
}
