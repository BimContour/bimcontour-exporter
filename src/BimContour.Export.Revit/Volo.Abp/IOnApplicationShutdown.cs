using System.Threading.Tasks;

namespace Volo.Abp;

internal interface IOnApplicationShutdown
{
	Task OnApplicationShutdownAsync(ApplicationShutdownContext context);

	void OnApplicationShutdown(ApplicationShutdownContext context);
}
