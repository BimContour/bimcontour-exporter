namespace Microsoft.Extensions.FileSystemGlobbing.Internal;

internal interface IPathSegment
{
	bool CanProduceStem { get; }

	bool Match(string value);
}
