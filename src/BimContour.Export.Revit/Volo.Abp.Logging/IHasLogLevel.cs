using Microsoft.Extensions.Logging;

namespace Volo.Abp.Logging;

internal interface IHasLogLevel
{
	LogLevel LogLevel { get; set; }
}
