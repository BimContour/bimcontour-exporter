using System.Diagnostics.CodeAnalysis;
using System.IO;

namespace Microsoft.Extensions.Configuration;

internal abstract class StreamConfigurationSource : IConfigurationSource
{
	public Stream? Stream
	{
		get;
		[param: _003Cdb4730a4_002D3c9c_002D409e_002D92ac_002Db48c07ded52a_003EDisallowNull]
		set;
	}

	public abstract IConfigurationProvider Build(IConfigurationBuilder builder);
}
