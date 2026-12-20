using System;
using System.Threading.Tasks;
using Volo.Abp.Modularity;

namespace Volo.Abp;

internal interface IAbpApplicationWithInternalServiceProvider : IAbpApplication, IModuleContainer, IApplicationInfoAccessor, IDisposable
{
	IServiceProvider CreateServiceProvider();

	Task InitializeAsync();

	void Initialize();
}
