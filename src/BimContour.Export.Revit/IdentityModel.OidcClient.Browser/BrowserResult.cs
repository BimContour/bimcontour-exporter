namespace IdentityModel.OidcClient.Browser;

internal class BrowserResult : Result
{
	public BrowserResultType ResultType { get; set; }

	public string Response { get; set; }
}
