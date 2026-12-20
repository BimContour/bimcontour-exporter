using System;
using Microsoft.Extensions.FileProviders;

namespace Microsoft.Extensions.Hosting;

[Obsolete("IHostingEnvironment has been deprecated. Use Microsoft.Extensions.Hosting.IHostEnvironment instead.")]
internal interface IHostingEnvironment
{
	string EnvironmentName { get; set; }

	string ApplicationName { get; set; }

	string ContentRootPath { get; set; }

	IFileProvider ContentRootFileProvider { get; set; }
}
