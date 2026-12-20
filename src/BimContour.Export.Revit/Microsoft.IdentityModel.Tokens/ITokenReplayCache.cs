using System;

namespace Microsoft.IdentityModel.Tokens;

internal interface ITokenReplayCache
{
	bool TryAdd(string securityToken, DateTime expiresOn);

	bool TryFind(string securityToken);
}
