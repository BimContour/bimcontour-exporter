namespace IdentityModel.OidcClient;

internal abstract class Result
{
	public virtual bool IsError => Error.IsPresent();

	public virtual string Error { get; set; }
}
