using System;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.Modularity;

namespace Volo.Abp;

internal interface IAbpApplication : IModuleContainer, IApplicationInfoAccessor, IDisposable
{
	Type StartupModuleType { get; }

	IServiceCollection Services { get; }

	IServiceProvider ServiceProvider { get; }

	Task ConfigureServicesAsync();

	Task ShutdownAsync();

	void Shutdown();
}
