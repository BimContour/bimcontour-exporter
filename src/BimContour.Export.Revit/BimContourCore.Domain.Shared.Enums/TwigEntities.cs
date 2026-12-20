using System;

namespace BimContourCore.Domain.Shared.Enums;

[Flags]
internal enum TwigEntities : uint
{
	None = 0u,
	HasStrictConditions = 1u,
	HasFlexibleCondition = 2u,
	HasParameter = 4u,
	HasUnit = 8u,
	HasPrice = 0x10u,
	HasTestPoints = 0x20u,
	HasTwigLinks = 0x40u,
	HasTwigCheckLinks = 0x80u,
	ALL = uint.MaxValue
}
