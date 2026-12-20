using System;

namespace MahApps.Metro.Controls;

[Flags]
internal enum NumericInput
{
	Numbers = 2,
	Decimal = 4,
	All = Numbers | Decimal
}
