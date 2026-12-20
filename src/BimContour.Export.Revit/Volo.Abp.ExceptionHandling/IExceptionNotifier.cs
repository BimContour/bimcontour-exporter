using System.Threading.Tasks;

namespace Volo.Abp.ExceptionHandling;

internal interface IExceptionNotifier
{
	Task NotifyAsync(ExceptionNotificationContext context);
}
