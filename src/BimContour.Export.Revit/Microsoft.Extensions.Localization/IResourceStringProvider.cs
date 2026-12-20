using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.Extensions.Localization;

internal interface IResourceStringProvider
{
	IList<string>? GetAllResourceStrings(CultureInfo culture, bool throwOnMissing);
}
