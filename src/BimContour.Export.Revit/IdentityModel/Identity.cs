using System.Collections.Generic;
using System.Security.Claims;
using System.Security.Cryptography.X509Certificates;
using IdentityModel.Internal;

namespace IdentityModel;

internal static class Identity
{
	public static ClaimsIdentity Anonymous => new ClaimsIdentity(new List<Claim>
	{
		new Claim("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name", "")
	});

	public static ClaimsIdentity Create(string authenticationType, params Claim[] claims)
	{
		return new ClaimsIdentity(claims, authenticationType, "name", "role");
	}

	public static ClaimsIdentity CreateFromCertificate(X509Certificate2 certificate, string authenticationType = "X.509", bool includeAllClaims = false)
	{
		List<Claim> list = new List<Claim>();
		string issuer = certificate.Issuer;
		list.Add(new Claim("issuer", issuer));
		string thumbprint = certificate.Thumbprint;
		list.Add(new Claim("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/thumbprint", thumbprint, "http://www.w3.org/2001/XMLSchema#base64Binary", issuer));
		string name = certificate.SubjectName.Name;
		if (name.IsPresent())
		{
			list.Add(new Claim("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/x500distinguishedname", name, "http://www.w3.org/2001/XMLSchema#string", issuer));
		}
		if (includeAllClaims)
		{
			name = certificate.SerialNumber;
			if (name.IsPresent())
			{
				list.Add(new Claim("http://schemas.microsoft.com/ws/2008/06/identity/claims/serialnumber", name, "http://www.w3.org/2001/XMLSchema#string", issuer));
			}
			name = certificate.GetNameInfo(X509NameType.DnsName, forIssuer: false);
			if (name.IsPresent())
			{
				list.Add(new Claim("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/dns", name, "http://www.w3.org/2001/XMLSchema#string", issuer));
			}
			name = certificate.GetNameInfo(X509NameType.SimpleName, forIssuer: false);
			if (name.IsPresent())
			{
				list.Add(new Claim("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name", name, "http://www.w3.org/2001/XMLSchema#string", issuer));
			}
			name = certificate.GetNameInfo(X509NameType.EmailName, forIssuer: false);
			if (name.IsPresent())
			{
				list.Add(new Claim("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress", name, "http://www.w3.org/2001/XMLSchema#string", issuer));
			}
			name = certificate.GetNameInfo(X509NameType.UpnName, forIssuer: false);
			if (name.IsPresent())
			{
				list.Add(new Claim("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/upn", name, "http://www.w3.org/2001/XMLSchema#string", issuer));
			}
			name = certificate.GetNameInfo(X509NameType.UrlName, forIssuer: false);
			if (name.IsPresent())
			{
				list.Add(new Claim("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/uri", name, "http://www.w3.org/2001/XMLSchema#string", issuer));
			}
		}
		return new ClaimsIdentity(list, authenticationType);
	}
}
