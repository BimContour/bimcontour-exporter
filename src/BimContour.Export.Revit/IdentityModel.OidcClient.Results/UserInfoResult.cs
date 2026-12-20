using System.Collections.Generic;
using System.Security.Claims;

namespace IdentityModel.OidcClient.Results;

internal class UserInfoResult : Result
{
	public virtual IEnumerable<Claim> Claims { get; internal set; }
}
