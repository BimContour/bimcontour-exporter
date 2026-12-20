using System;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Internal.Telemetry.Activity.Contracts;
using Volo.Abp.Internal.Telemetry.Constants.Enums;
using Volo.Abp.Modularity;
using Volo.Abp.Reflection;

namespace Volo.Abp.Internal.Telemetry.Activity.Providers;

[ExposeServices(new Type[]
{
	typeof(ITelemetryActivityEventEnricher),
	typeof(IHasParentTelemetryActivityEventEnricher<TelemetryApplicationInfoEnricher>)
})]
internal sealed class TelemetryModuleInfoEnricher : TelemetryActivityEventEnricher, IHasParentTelemetryActivityEventEnricher<TelemetryApplicationInfoEnricher>
{
	private readonly IModuleContainer _moduleContainer;

	private readonly IAssemblyFinder _assemblyFinder;

	public TelemetryModuleInfoEnricher(IModuleContainer moduleContainer, IAssemblyFinder assemblyFinder, IServiceProvider serviceProvider)
		: base(serviceProvider)
	{
		_moduleContainer = moduleContainer;
		_assemblyFinder = assemblyFinder;
	}

	protected override Task<bool> CanExecuteAsync(ActivityContext context)
	{
		return Task.FromResult(context.SessionType == SessionType.ApplicationRuntime);
	}

	protected override Task ExecuteAsync(ActivityContext context)
	{
		context.Current["ModuleCount"] = _moduleContainer.Modules.Count;
		context.Current["ProjectCount"] = _assemblyFinder.Assemblies.Count((Assembly x) => !x.FullName.IsNullOrEmpty() && !x.FullName.StartsWith("Volo."));
		return Task.CompletedTask;
	}
}
