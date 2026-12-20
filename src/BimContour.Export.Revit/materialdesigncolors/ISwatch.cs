using System.Collections.Generic;
using System.Windows.Media;

namespace MaterialDesignColors;

internal interface ISwatch
{
	string Name { get; }

	IDictionary<MaterialDesignColor, Color> Lookup { get; }
}
