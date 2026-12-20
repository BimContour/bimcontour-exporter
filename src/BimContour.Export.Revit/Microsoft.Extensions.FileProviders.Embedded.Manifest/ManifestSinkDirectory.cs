using System;
using Microsoft.Extensions.Primitives;

namespace Microsoft.Extensions.FileProviders.Embedded.Manifest;

internal sealed class ManifestSinkDirectory : ManifestDirectory
{
	public static ManifestDirectory Instance { get; } = new ManifestSinkDirectory();

	private ManifestSinkDirectory()
		: base(string.Empty, Array.Empty<ManifestEntry>())
	{
		SetParent(this);
		Children = new ManifestSinkDirectory[1] { this };
	}

	public override ManifestEntry Traverse(StringSegment segment)
	{
		return this;
	}
}
