using System.Collections.Generic;

namespace Microsoft.Extensions.Configuration;

internal interface IConfigurationRoot : IConfiguration
{
	IEnumerable<IConfigurationProvider> Providers { get; }

	void Reload();
}
