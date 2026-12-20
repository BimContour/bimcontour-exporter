using System;
using System.IO;

namespace Microsoft.Extensions.Configuration;

internal abstract class StreamConfigurationProvider : ConfigurationProvider
{
	private bool _loaded;

	public StreamConfigurationSource Source { get; }

	public StreamConfigurationProvider(StreamConfigurationSource source)
	{
		_003Cdb4730a4_002D3c9c_002D409e_002D92ac_002Db48c07ded52a_003EExceptionPolyfills.ThrowIfNull(source, "source");
		Source = source;
	}

	public abstract void Load(Stream stream);

	public override void Load()
	{
		if (_loaded)
		{
			throw new InvalidOperationException(_003Cdb4730a4_002D3c9c_002D409e_002D92ac_002Db48c07ded52a_003ESR.StreamConfigurationProvidersAlreadyLoaded);
		}
		if (Source.Stream == null)
		{
			throw new InvalidOperationException(_003Cdb4730a4_002D3c9c_002D409e_002D92ac_002Db48c07ded52a_003ESR.StreamConfigurationSourceStreamCannotBeNull);
		}
		Load(Source.Stream);
		_loaded = true;
	}
}
