using System.Collections.Generic;
using Microsoft.Extensions.Primitives;

namespace Microsoft.Extensions.Configuration;

internal interface IConfiguration
{
	string? this[string key] { get; set; }

	IConfigurationSection GetSection(string key);

	IEnumerable<IConfigurationSection> GetChildren();

	IChangeToken GetReloadToken();
}
