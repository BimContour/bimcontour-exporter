using System.Collections.Generic;

namespace Microsoft.Extensions.FileSystemGlobbing.Internal;

internal interface ILinearPattern : IPattern
{
	IList<IPathSegment> Segments { get; }
}
