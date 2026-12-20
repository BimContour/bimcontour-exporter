using System.Collections.Generic;
using Volo.Abp.Collections;

namespace Volo.Abp.Security.Claims;

internal class AbpClaimsPrincipalFactoryOptions
{
	public ITypeList<IAbpClaimsPrincipalContributor> Contributors { get; }

	public ITypeList<IAbpDynamicClaimsPrincipalContributor> DynamicContributors { get; }

	public List<string> DynamicClaims { get; }

	public bool IsRemoteRefreshEnabled { get; set; }

	public string RemoteRefreshUrl { get; set; }

	public Dictionary<string, List<string>> ClaimsMap { get; set; }

	public bool IsDynamicClaimsEnabled { get; set; }

	public AbpClaimsPrincipalFactoryOptions()
	{
		Contributors = new TypeList<IAbpClaimsPrincipalContributor>();
		DynamicContributors = new TypeList<IAbpDynamicClaimsPrincipalContributor>();
		DynamicClaims = new List<string>
		{
			AbpClaimTypes.UserName,
			AbpClaimTypes.Name,
			AbpClaimTypes.SurName,
			AbpClaimTypes.Role,
			AbpClaimTypes.Email,
			AbpClaimTypes.EmailVerified,
			AbpClaimTypes.PhoneNumber,
			AbpClaimTypes.PhoneNumberVerified
		};
		RemoteRefreshUrl = "/api/account/dynamic-claims/refresh";
		IsRemoteRefreshEnabled = true;
		ClaimsMap = new Dictionary<string, List<string>>
		{
			{
				AbpClaimTypes.UserName,
				new List<string> { "preferred_username", "unique_name", "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name" }
			},
			{
				AbpClaimTypes.Name,
				new List<string> { "given_name", "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/givenname" }
			},
			{
				AbpClaimTypes.SurName,
				new List<string> { "family_name", "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/surname" }
			},
			{
				AbpClaimTypes.Role,
				new List<string> { "role", "roles", "http://schemas.microsoft.com/ws/2008/06/identity/claims/role" }
			},
			{
				AbpClaimTypes.Email,
				new List<string> { "email", "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress" }
			}
		};
		IsDynamicClaimsEnabled = false;
	}
}
