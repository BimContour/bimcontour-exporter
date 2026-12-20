using Microsoft.Extensions.Logging;

namespace Volo.Abp.Logging;

internal interface IExceptionWithSelfLogging
{
	void Log(ILogger logger);
}
