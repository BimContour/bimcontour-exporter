using System.Collections.Generic;
using Microsoft.Extensions.Logging;

namespace Volo.Abp.Logging;

internal interface IInitLogger<out T> : ILogger<T>, ILogger
{
	List<AbpInitLogEntry> Entries { get; }
}
