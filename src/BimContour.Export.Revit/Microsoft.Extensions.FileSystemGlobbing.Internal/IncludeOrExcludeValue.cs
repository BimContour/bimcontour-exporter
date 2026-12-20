namespace Microsoft.Extensions.FileSystemGlobbing.Internal;

internal struct IncludeOrExcludeValue<TValue>
{
	internal TValue Value;

	internal bool IsInclude;
}
