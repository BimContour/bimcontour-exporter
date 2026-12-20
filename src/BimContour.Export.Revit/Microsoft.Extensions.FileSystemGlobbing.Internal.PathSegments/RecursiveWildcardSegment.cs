namespace Microsoft.Extensions.FileSystemGlobbing.Internal.PathSegments;

internal class RecursiveWildcardSegment : IPathSegment
{
	public bool CanProduceStem => true;

	public bool Match(string value)
	{
		return false;
	}
}
