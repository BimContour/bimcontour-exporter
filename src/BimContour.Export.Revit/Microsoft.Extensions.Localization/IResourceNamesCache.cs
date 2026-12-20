using System;
using System.Collections.Generic;

namespace Microsoft.Extensions.Localization;

internal interface IResourceNamesCache
{
	IList<string>? GetOrAdd(string name, Func<string, IList<string>?> valueFactory);
}
