using System;
using System.Threading.Tasks;
using Volo.Abp.Modularity;

namespace Volo.Abp;

internal interface IAbpApplicationWithExternalServiceProvider : IAbpApplication, IModuleContainer, IApplicationInfoAccessor, IDisposable
{
	void SetServiceProvider(IServiceProvider serviceProvider);

	Task InitializeAsync(IServiceProvider serviceProvider);

	void Initialize(IServiceProvider serviceProvider);
}
