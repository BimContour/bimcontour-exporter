using System;

namespace Microsoft.IdentityModel.Tokens;

internal delegate bool LifetimeValidator(DateTime? notBefore, DateTime? expires, SecurityToken securityToken, TokenValidationParameters validationParameters);
