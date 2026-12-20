using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using Microsoft.AspNetCore.Shared;
using Microsoft.Extensions.FileProviders.Embedded;
using Microsoft.Extensions.Primitives;

namespace Microsoft.Extensions.FileProviders;

internal class EmbeddedFileProvider : IFileProvider
{
	private static readonly char[] _invalidFileNameChars = (from c in Path.GetInvalidFileNameChars()
		where c != '/' && c != '\\'
		select c).ToArray();

	private readonly Assembly _assembly;

	private readonly string _baseNamespace;

	private readonly DateTimeOffset _lastModified;

	public EmbeddedFileProvider(Assembly assembly)
		: this(assembly, assembly?.GetName()?.Name)
	{
	}

	[_003C1ac23baa_002D269b_002D45c9_002Dafeb_002D23fbb2dd0f50_003EUnconditionalSuppressMessage("SingleFile", "IL3000:Assembly.Location", Justification = "The code handles if the Assembly.Location is empty. Workaround https://github.com/dotnet/runtime/issues/83607")]
	public EmbeddedFileProvider(Assembly assembly, string? baseNamespace)
	{
		_003C1ac23baa_002D269b_002D45c9_002Dafeb_002D23fbb2dd0f50_003EArgumentNullThrowHelper.ThrowIfNull(assembly, "assembly");
		_baseNamespace = (string.IsNullOrEmpty(baseNamespace) ? string.Empty : (baseNamespace + "."));
		_assembly = assembly;
		_lastModified = DateTimeOffset.UtcNow;
		string location = assembly.Location;
		if (!string.IsNullOrEmpty(location))
		{
			try
			{
				_lastModified = File.GetLastWriteTimeUtc(location);
			}
			catch (PathTooLongException)
			{
			}
			catch (UnauthorizedAccessException)
			{
			}
		}
	}

	public IFileInfo GetFileInfo(string subpath)
	{
		if (string.IsNullOrEmpty(subpath))
		{
			return new NotFoundFileInfo(subpath);
		}
		StringBuilder stringBuilder = new StringBuilder(_baseNamespace.Length + subpath.Length);
		stringBuilder.Append(_baseNamespace);
		if (subpath.StartsWith("/", StringComparison.Ordinal))
		{
			subpath = subpath.Substring(1, subpath.Length - 1);
		}
		string value = MakeValidEverettIdentifier(Path.GetDirectoryName(subpath));
		if (!string.IsNullOrEmpty(value))
		{
			stringBuilder.Append(value);
			stringBuilder.Append('.');
		}
		stringBuilder.Append(Path.GetFileName(subpath));
		string text = stringBuilder.ToString();
		if (HasInvalidPathChars(text))
		{
			return new NotFoundFileInfo(text);
		}
		string fileName = Path.GetFileName(subpath);
		if (_assembly.GetManifestResourceInfo(text) == null)
		{
			return new NotFoundFileInfo(fileName);
		}
		return new EmbeddedResourceFileInfo(_assembly, text, fileName, _lastModified);
	}

	public IDirectoryContents GetDirectoryContents(string subpath)
	{
		if (subpath == null)
		{
			return NotFoundDirectoryContents.Singleton;
		}
		if (subpath.Length != 0 && !string.Equals(subpath, "/", StringComparison.Ordinal))
		{
			return NotFoundDirectoryContents.Singleton;
		}
		List<IFileInfo> list = new List<IFileInfo>();
		string[] manifestResourceNames = _assembly.GetManifestResourceNames();
		foreach (string text in manifestResourceNames)
		{
			if (text.StartsWith(_baseNamespace, StringComparison.Ordinal))
			{
				list.Add(new EmbeddedResourceFileInfo(_assembly, text, text.Substring(_baseNamespace.Length), _lastModified));
			}
		}
		return new EnumerableDirectoryContents(list);
	}

	public IChangeToken Watch(string pattern)
	{
		return NullChangeToken.Singleton;
	}

	private static bool HasInvalidPathChars(string path)
	{
		return path.IndexOfAny(_invalidFileNameChars) != -1;
	}

	private static bool IsValidEverettIdFirstChar(char c)
	{
		if (!char.IsLetter(c))
		{
			return CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.ConnectorPunctuation;
		}
		return true;
	}

	private static bool IsValidEverettIdChar(char c)
	{
		UnicodeCategory unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(c);
		if (!char.IsLetterOrDigit(c) && unicodeCategory != UnicodeCategory.ConnectorPunctuation && unicodeCategory != UnicodeCategory.NonSpacingMark && unicodeCategory != UnicodeCategory.SpacingCombiningMark)
		{
			return unicodeCategory == UnicodeCategory.EnclosingMark;
		}
		return true;
	}

	private static void MakeValidEverettSubFolderIdentifier(StringBuilder builder, string subName)
	{
		if (string.IsNullOrEmpty(subName))
		{
			return;
		}
		if (IsValidEverettIdFirstChar(subName[0]))
		{
			builder.Append(subName[0]);
		}
		else
		{
			builder.Append('_');
			if (IsValidEverettIdChar(subName[0]))
			{
				builder.Append(subName[0]);
			}
		}
		for (int i = 1; i < subName.Length; i++)
		{
			if (!IsValidEverettIdChar(subName[i]))
			{
				builder.Append('_');
			}
			else
			{
				builder.Append(subName[i]);
			}
		}
	}

	internal static void MakeValidEverettFolderIdentifier(StringBuilder builder, string name)
	{
		if (!string.IsNullOrEmpty(name))
		{
			int length = builder.Length;
			string[] array = name.Split('.');
			MakeValidEverettSubFolderIdentifier(builder, array[0]);
			for (int i = 1; i < array.Length; i++)
			{
				builder.Append('.');
				MakeValidEverettSubFolderIdentifier(builder, array[i]);
			}
			if (builder.Length - length == 1 && builder[length] == '_')
			{
				builder.Append('_');
			}
		}
	}

	private static string MakeValidEverettIdentifier(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			return name;
		}
		StringBuilder stringBuilder = new StringBuilder(name.Length);
		string[] array = name.Split('/', '\\');
		MakeValidEverettFolderIdentifier(stringBuilder, array[0]);
		for (int i = 1; i < array.Length; i++)
		{
			stringBuilder.Append('.');
			MakeValidEverettFolderIdentifier(stringBuilder, array[i]);
		}
		return stringBuilder.ToString();
	}
}
