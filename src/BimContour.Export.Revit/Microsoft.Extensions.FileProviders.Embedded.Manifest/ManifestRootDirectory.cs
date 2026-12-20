namespace Microsoft.Extensions.FileProviders.Embedded.Manifest;

internal sealed class ManifestRootDirectory : ManifestDirectory
{
	public ManifestRootDirectory(ManifestEntry[] children)
		: base(string.Empty, children)
	{
		SetParent(ManifestSinkDirectory.Instance);
	}

	public override ManifestDirectory ToRootDirectory()
	{
		return this;
	}
}
