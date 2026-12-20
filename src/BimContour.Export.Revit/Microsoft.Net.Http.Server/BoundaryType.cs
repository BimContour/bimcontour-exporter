namespace Microsoft.Net.Http.Server;

internal enum BoundaryType
{
	None,
	Chunked,
	ContentLength,
	Close,
	PassThrough,
	Invalid
}
