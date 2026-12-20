using System;

namespace Microsoft.Extensions.Configuration;

internal class FileLoadExceptionContext
{
	public FileConfigurationProvider Provider { get; set; }

	public Exception Exception { get; set; }

	public bool Ignore { get; set; }
}
