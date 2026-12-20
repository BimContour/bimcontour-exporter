using Microsoft.AspNetCore.Shared;
using Microsoft.Extensions.Primitives;

namespace Microsoft.Extensions.FileProviders.Embedded.Manifest;

internal sealed class ManifestFile : ManifestEntry
{
	public string ResourcePath { get; }

	public ManifestFile(string name, string resourcePath)
		: base(name)
	{
		_003C1ac23baa_002D269b_002D45c9_002Dafeb_002D23fbb2dd0f50_003EArgumentThrowHelper.ThrowIfNullOrWhiteSpace(name, "name");
		_003C1ac23baa_002D269b_002D45c9_002Dafeb_002D23fbb2dd0f50_003EArgumentThrowHelper.ThrowIfNullOrWhiteSpace(resourcePath, "resourcePath");
		ResourcePath = resourcePath;
	}

	public override ManifestEntry Traverse(StringSegment segment)
	{
		return ManifestEntry.UnknownPath;
	}
}
