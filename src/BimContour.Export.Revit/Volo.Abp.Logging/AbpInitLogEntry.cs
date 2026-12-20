using System;
using Microsoft.Extensions.Logging;

namespace Volo.Abp.Logging;

internal class AbpInitLogEntry
{
	public string CategoryName { get; set; }

	public LogLevel LogLevel { get; set; }

	public EventId EventId { get; set; }

	public object State { get; set; }

	public Exception? Exception { get; set; }

	public Func<object, Exception?, string> Formatter { get; set; }

	public string Message => Formatter(State, Exception);
}
