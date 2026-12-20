using System;
using System.Collections.Generic;

namespace Microsoft.Extensions.Configuration.CommandLine;

internal class CommandLineConfigurationSource : IConfigurationSource
{
	public IDictionary<string, string>? SwitchMappings { get; set; }

	public IEnumerable<string> Args { get; set; } = Array.Empty<string>();

	public IConfigurationProvider Build(IConfigurationBuilder builder)
	{
		return new CommandLineConfigurationProvider(Args, SwitchMappings);
	}
}
