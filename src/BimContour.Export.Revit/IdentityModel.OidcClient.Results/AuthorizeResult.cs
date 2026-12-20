namespace IdentityModel.OidcClient.Results;

internal class AuthorizeResult : Result
{
	public virtual string Data { get; set; }

	public virtual AuthorizeState State { get; set; }
}
