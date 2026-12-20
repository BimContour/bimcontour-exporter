using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace IdentityModel.Client;

public class UserInfoResponse : ProtocolResponse
{
	public IEnumerable<Claim> Claims { get; private set; }

	protected override Task InitializeAsync(object initializationData = null)
	{
		if (!IsError)
		{
			Claims = Json.ToClaims();
		}
		else
		{
			Claims = Enumerable.Empty<Claim>();
		}
		return Task.CompletedTask;
	}
}
