using System.Collections.Generic;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Volo.Abp.Modularity;

internal class ServiceConfigurationContext
{
	private IConfiguration? _configuration;

	public IServiceCollection Services { get; }

	public IConfiguration Configuration => _configuration ?? (_configuration = Services.GetConfiguration());

	public IDictionary<string, object?> Items { get; }

	public object? this[string key]
	{
		get
		{
			return Items.GetOrDefault(key);
		}
		set
		{
			Items[key] = value;
		}
	}

	public ServiceConfigurationContext(IServiceCollection services)
	{
		Services = Check.NotNull(services, "services");
		Items = new Dictionary<string, object>();
	}
}
