using System;
using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace Volo.Abp.ExceptionHandling;

[ExposeServices(new Type[] { typeof(IExceptionSubscriber) })]
internal abstract class ExceptionSubscriber : IExceptionSubscriber, ITransientDependency
{
	public abstract Task HandleAsync(ExceptionNotificationContext context);
}
