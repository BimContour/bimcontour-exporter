using System;

namespace Volo.Abp.ObjectExtending;

[Flags]
internal enum MappingPropertyDefinitionChecks : byte
{
	Null = 0,
	None = 1,
	Source = 2,
	Destination = 4,
	Both = Source | Destination
}
