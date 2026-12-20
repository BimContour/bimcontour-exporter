using System.Collections.Generic;
using System.Globalization;

namespace BimContour.Export.Revit.Localization;

public interface ILocalizationProvider
{
	IEnumerable<CultureInfo> Cultures { get; }

	object Localize(string key);
}
