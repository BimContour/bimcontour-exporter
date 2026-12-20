using System.Collections.Generic;

namespace Microsoft.IdentityModel.Tokens;

internal delegate IEnumerable<SecurityKey> IssuerSigningKeyResolver(string token, SecurityToken securityToken, string kid, TokenValidationParameters validationParameters);
