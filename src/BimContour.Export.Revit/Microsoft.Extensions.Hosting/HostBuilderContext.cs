using System;
using System.Collections.Generic;
using Microsoft.Extensions.Configuration;

namespace Microsoft.Extensions.Hosting;

internal class HostBuilderContext
{
	public IHostEnvironment HostingEnvironment { get; set; }

	public IConfiguration Configuration { get; set; }

	public IDictionary<object, object> Properties { get; }

	public HostBuilderContext(IDictionary<object, object> properties)
	{
		_003Cd37e1eb3_002Dcee9_002D4b5b_002Dbadf_002De257b42bbaed_003EExceptionPolyfills.ThrowIfNull(properties, "properties");
		Properties = properties;
	}
}
