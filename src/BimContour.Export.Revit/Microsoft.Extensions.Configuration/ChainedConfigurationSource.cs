using System.Diagnostics.CodeAnalysis;

namespace Microsoft.Extensions.Configuration;

internal class ChainedConfigurationSource : IConfigurationSource
{
	public IConfiguration? Configuration
	{
		get;
		[param: _003Cdb4730a4_002D3c9c_002D409e_002D92ac_002Db48c07ded52a_003EDisallowNull]
		set;
	}

	public bool ShouldDisposeConfiguration { get; set; }

	public IConfigurationProvider Build(IConfigurationBuilder builder)
	{
		return new ChainedConfigurationProvider(this);
	}
}
