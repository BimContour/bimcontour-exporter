using System.Collections.Generic;

namespace Microsoft.Extensions.Logging.Abstractions;

internal interface IBufferedLogger
{
	void LogRecords(IEnumerable<BufferedLogRecord> records);
}
