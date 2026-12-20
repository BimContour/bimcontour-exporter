namespace BimContour.Export.Revit;

public class BimContourCoreUrls
{
	// BimContour Storage is the default endpoint. The legacy advanced features are
	// retained for future adapters; they are not exposed on the public ribbon.
	private string ModelsServer = "http://127.0.0.1:8788";

	private string DataServer = "http://127.0.0.1:8788";

	private string AuthorityServer = "http://127.0.0.1:8788";

	private string CompanyServer = "http://127.0.0.1:8788";

	private string ProjectServer = "http://127.0.0.1:8788";

	public static BimContourCoreUrls Instance { get; }

	static BimContourCoreUrls()
	{
		Instance = new BimContourCoreUrls();
	}

	private BimContourCoreUrls()
	{
	}

	public string GetModelsServer()
	{
		return ModelsServer;
	}

	public string GetDataServer()
	{
		return DataServer;
	}

	public string GetAuthorityServer()
	{
		return AuthorityServer;
	}

	public string GetCompanyServer()
	{
		return CompanyServer;
	}

	public string GetProjectControlServer()
	{
		return ProjectServer;
	}

	public string GetRevitAgentService()
	{
		return "http://127.0.0.1:8788";
	}

	public void SetModelsServer(string str)
	{
		ModelsServer = str;
	}

	public void SetDataServer(string str)
	{
		DataServer = str;
	}

	public void SetAuthorityServer(string str)
	{
		AuthorityServer = str;
	}

	public void SetCompanyServer(string str)
	{
		CompanyServer = str;
	}

	public void SetProjectControlServer(string str)
	{
		ProjectServer = str;
	}
}
