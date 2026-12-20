using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Volo.Abp.Logging;
using Volo.Abp.Modularity;
using Volo.Abp.Reflection;
using Volo.Abp.SimpleStateChecking;
using Volo.Abp.StaticDefinitions;

namespace Volo.Abp.Internal;

internal static class InternalServiceCollectionExtensions
{
	internal static void AddCoreServices(this IServiceCollection services)
	{
		services.AddOptions();
		services.AddLogging();
		services.AddLocalization();
	}

	internal static void AddCoreAbpServices(this IServiceCollection services, IAbpApplication abpApplication, AbpApplicationCreationOptions applicationCreationOptions)
	{
		ModuleLoader instance = new ModuleLoader();
		AssemblyFinder assemblyFinder = new AssemblyFinder(abpApplication);
		if (!services.IsAdded<IConfiguration>())
		{
			services.ReplaceConfiguration(ConfigurationHelper.BuildConfiguration(applicationCreationOptions.Configuration));
		}
		services.TryAddSingleton((IModuleLoader)instance);
		services.TryAddSingleton((IAssemblyFinder)assemblyFinder);
		services.TryAddSingleton((IInitLoggerFactory)new DefaultInitLoggerFactory());
		TypeFinder instance2 = new TypeFinder(services.GetInitLogger<TypeFinder>(), assemblyFinder);
		services.TryAddSingleton((ITypeFinder)instance2);
		services.AddAssemblyOf<IAbpApplication>();
		services.AddTransient(typeof(ISimpleStateCheckerManager<>), typeof(SimpleStateCheckerManager<>));
		services.AddSingleton(typeof(IStaticDefinitionCache<, >), typeof(StaticDefinitionCache<, >));
		services.Configure((AbpModuleLifecycleOptions options) =>
		{
			options.Contributors.Add<OnPreApplicationInitializationModuleLifecycleContributor>();
			options.Contributors.Add<OnApplicationInitializationModuleLifecycleContributor>();
			options.Contributors.Add<OnPostApplicationInitializationModuleLifecycleContributor>();
			options.Contributors.Add<OnApplicationShutdownModuleLifecycleContributor>();
		});
	}
}
