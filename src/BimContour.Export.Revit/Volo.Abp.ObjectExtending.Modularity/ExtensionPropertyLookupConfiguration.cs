namespace Volo.Abp.ObjectExtending.Modularity;

internal class ExtensionPropertyLookupConfiguration
{
	public string Url { get; set; }

	public string ResultListPropertyName { get; set; } = "items";

	public string DisplayPropertyName { get; set; } = "text";

	public string ValuePropertyName { get; set; } = "id";

	public string FilterParamName { get; set; } = "filter";
}
