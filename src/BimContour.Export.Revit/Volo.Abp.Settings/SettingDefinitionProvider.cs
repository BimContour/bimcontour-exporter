using Volo.Abp.DependencyInjection;

namespace Volo.Abp.Settings;

internal abstract class SettingDefinitionProvider : ISettingDefinitionProvider, ITransientDependency
{
	public abstract void Define(ISettingDefinitionContext context);
}
