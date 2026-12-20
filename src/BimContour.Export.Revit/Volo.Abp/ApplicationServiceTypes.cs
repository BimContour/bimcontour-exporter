using System;

namespace Volo.Abp;

[Flags]
internal enum ApplicationServiceTypes : byte
{
	ApplicationServices = 1,
	IntegrationServices = 2,
	All = ApplicationServices | IntegrationServices
}
