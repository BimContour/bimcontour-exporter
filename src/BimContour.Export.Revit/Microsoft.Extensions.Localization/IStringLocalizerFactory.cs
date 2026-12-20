using System;

namespace Microsoft.Extensions.Localization;

internal interface IStringLocalizerFactory
{
	IStringLocalizer Create(Type resourceSource);

	IStringLocalizer Create(string baseName, string location);
}
