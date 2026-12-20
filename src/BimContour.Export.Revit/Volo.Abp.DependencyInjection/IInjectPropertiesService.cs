namespace Volo.Abp.DependencyInjection;

internal interface IInjectPropertiesService
{
	TService InjectProperties<TService>(TService instance) where TService : notnull;

	TService InjectUnsetProperties<TService>(TService instance) where TService : notnull;
}
