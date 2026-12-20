using System.Security.Claims;
using System.Security.Cryptography.X509Certificates;

namespace IdentityModel;

internal static class Principal
{
	public static ClaimsPrincipal Anonymous => new ClaimsPrincipal(Identity.Anonymous);

	public static ClaimsPrincipal Create(string authenticationType, params Claim[] claims)
	{
		return new ClaimsPrincipal(Identity.Create(authenticationType, claims));
	}

	public static ClaimsPrincipal CreateFromCertificate(X509Certificate2 certificate, string authenticationType = "X.509", bool includeAllClaims = false)
	{
		return new ClaimsPrincipal(Identity.CreateFromCertificate(certificate, authenticationType, includeAllClaims));
	}
}
