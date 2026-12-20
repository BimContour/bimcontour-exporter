namespace BimContour.Export.Revit;

public class AppSettings
{
	public string ModelsServer { get; set; }

	public string DataServer { get; set; }

	public string AuthorityServer { get; set; }

	public string CompanyServer { get; set; }

	public string ProjectControlServer { get; set; }

	public ProxySettings ProxySettings { get; set; } = new ProxySettings();
}
