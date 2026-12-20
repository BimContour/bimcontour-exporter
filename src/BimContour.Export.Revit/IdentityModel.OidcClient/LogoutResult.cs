namespace IdentityModel.OidcClient;

internal class LogoutResult : Result
{
	public string Response { get; set; }

	public LogoutResult()
	{
	}

	public LogoutResult(string error)
	{
		Error = error;
	}
}
