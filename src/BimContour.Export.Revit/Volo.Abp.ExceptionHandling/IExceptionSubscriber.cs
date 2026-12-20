using System.Threading.Tasks;

namespace Volo.Abp.ExceptionHandling;

internal interface IExceptionSubscriber
{
	Task HandleAsync(ExceptionNotificationContext context);
}
