namespace Microsoft.Extensions.FileSystemGlobbing.Internal;

internal interface IPattern
{
	IPatternContext CreatePatternContextForInclude();

	IPatternContext CreatePatternContextForExclude();
}
