using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Shared;
using Microsoft.Extensions.Primitives;

namespace Microsoft.Extensions.FileProviders.Embedded.Manifest;

internal class ManifestDirectory : ManifestEntry
{
	public IReadOnlyList<ManifestEntry> Children { get; protected set; }

	protected ManifestDirectory(string name, ManifestEntry[] children)
		: base(name)
	{
		_003C1ac23baa_002D269b_002D45c9_002Dafeb_002D23fbb2dd0f50_003EArgumentNullThrowHelper.ThrowIfNull(children, "children");
		Children = children;
	}

	public override ManifestEntry Traverse(StringSegment segment)
	{
		if (segment.Equals(".", StringComparison.Ordinal))
		{
			return this;
		}
		if (segment.Equals("..", StringComparison.Ordinal))
		{
			return Parent ?? ManifestEntry.UnknownPath;
		}
		foreach (ManifestEntry child in Children)
		{
			if (segment.Equals(child.Name, StringComparison.OrdinalIgnoreCase))
			{
				return child;
			}
		}
		return ManifestEntry.UnknownPath;
	}

	public virtual ManifestDirectory ToRootDirectory()
	{
		return CreateRootDirectory(CopyChildren());
	}

	public static ManifestDirectory CreateDirectory(string name, ManifestEntry[] children)
	{
		_003C1ac23baa_002D269b_002D45c9_002Dafeb_002D23fbb2dd0f50_003EArgumentThrowHelper.ThrowIfNullOrWhiteSpace(name, "name");
		_003C1ac23baa_002D269b_002D45c9_002Dafeb_002D23fbb2dd0f50_003EArgumentNullThrowHelper.ThrowIfNull(children, "children");
		ManifestDirectory manifestDirectory = new ManifestDirectory(name, children);
		ValidateChildrenAndSetParent(children, manifestDirectory);
		return manifestDirectory;
	}

	public static ManifestRootDirectory CreateRootDirectory(ManifestEntry[] children)
	{
		_003C1ac23baa_002D269b_002D45c9_002Dafeb_002D23fbb2dd0f50_003EArgumentNullThrowHelper.ThrowIfNull(children, "children");
		ManifestRootDirectory manifestRootDirectory = new ManifestRootDirectory(children);
		ValidateChildrenAndSetParent(children, manifestRootDirectory);
		return manifestRootDirectory;
	}

	internal static void ValidateChildrenAndSetParent(ManifestEntry[] children, ManifestDirectory parent)
	{
		foreach (ManifestEntry obj in children)
		{
			if (obj == ManifestEntry.UnknownPath)
			{
				throw new InvalidOperationException("Invalid entry type 'ManifestSinkDirectory'");
			}
			if (obj is ManifestRootDirectory)
			{
				throw new InvalidOperationException("Can't add a root folder as a child");
			}
			obj.SetParent(parent);
		}
	}

	private ManifestEntry[] CopyChildren()
	{
		List<ManifestEntry> list = new List<ManifestEntry>(Children.Count);
		for (int i = 0; i < Children.Count; i++)
		{
			ManifestEntry manifestEntry = Children[i];
			if (!(manifestEntry is ManifestSinkDirectory) && !(manifestEntry is ManifestRootDirectory))
			{
				if (!(manifestEntry is ManifestDirectory manifestDirectory))
				{
					if (!(manifestEntry is ManifestFile manifestFile))
					{
						throw new InvalidOperationException("Unexpected manifest node.");
					}
					ManifestFile item = new ManifestFile(manifestFile.Name, manifestFile.ResourcePath);
					list.Add(item);
				}
				else
				{
					ManifestEntry[] children = manifestDirectory.CopyChildren();
					ManifestDirectory item2 = CreateDirectory(manifestDirectory.Name, children);
					list.Add(item2);
				}
				continue;
			}
			throw new InvalidOperationException("Unexpected manifest node.");
		}
		return list.ToArray();
	}
}
