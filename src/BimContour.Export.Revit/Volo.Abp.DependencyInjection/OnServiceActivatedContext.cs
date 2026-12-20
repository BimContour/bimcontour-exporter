namespace Volo.Abp.DependencyInjection;

internal class OnServiceActivatedContext : IOnServiceActivatedContext
{
	public object Instance { get; set; }

	public OnServiceActivatedContext(object instance)
	{
		Instance = instance;
	}
}
