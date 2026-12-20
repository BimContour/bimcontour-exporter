using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Microsoft.Extensions.Logging.Abstractions;

internal abstract class BufferedLogRecord
{
	public abstract DateTimeOffset Timestamp { get; }

	public abstract LogLevel LogLevel { get; }

	public abstract EventId EventId { get; }

	public virtual string? Exception => null;

	public virtual ActivitySpanId? ActivitySpanId => null;

	public virtual ActivityTraceId? ActivityTraceId => null;

	public virtual int? ManagedThreadId => null;

	public virtual string? FormattedMessage => null;

	public virtual string? MessageTemplate => null;

	public virtual IReadOnlyList<KeyValuePair<string, object?>> Attributes => Array.Empty<KeyValuePair<string, object>>();
}
