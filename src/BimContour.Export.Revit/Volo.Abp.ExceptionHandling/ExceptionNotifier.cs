using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Volo.Abp.DependencyInjection;

namespace Volo.Abp.ExceptionHandling;

internal class ExceptionNotifier : IExceptionNotifier, ITransientDependency
{
	public ILogger<ExceptionNotifier> Logger { get; set; }

	protected IServiceScopeFactory ServiceScopeFactory { get; }

	public ExceptionNotifier(IServiceScopeFactory serviceScopeFactory)
	{
		ServiceScopeFactory = serviceScopeFactory;
		Logger = NullLogger<ExceptionNotifier>.Instance;
	}

	public virtual async Task NotifyAsync(ExceptionNotificationContext context)
	{
		Check.NotNull(context, "context");
		using IServiceScope scope = ServiceScopeFactory.CreateScope();
		IEnumerable<IExceptionSubscriber> services = scope.ServiceProvider.GetServices<IExceptionSubscriber>();
		foreach (IExceptionSubscriber exceptionSubscriber in services)
		{
			try
			{
				await exceptionSubscriber.HandleAsync(context).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (Exception ex)
			{
				Logger.LogWarning("Exception subscriber of type " + exceptionSubscriber.GetType().AssemblyQualifiedName + " has thrown an exception!");
				Logger.LogException(ex, LogLevel.Warning);
			}
		}
	}
}
