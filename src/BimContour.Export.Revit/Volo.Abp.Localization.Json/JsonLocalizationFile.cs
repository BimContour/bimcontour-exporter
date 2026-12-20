using System.Collections.Generic;

namespace Volo.Abp.Localization.Json;

internal class JsonLocalizationFile
{
	public string Culture { get; set; }

	public Dictionary<string, object> Texts { get; set; } = new Dictionary<string, object>();
}
