using System.Collections.Generic;

namespace Microsoft.IdentityModel.Tokens;

internal delegate bool AudienceValidator(IEnumerable<string> audiences, SecurityToken securityToken, TokenValidationParameters validationParameters);
