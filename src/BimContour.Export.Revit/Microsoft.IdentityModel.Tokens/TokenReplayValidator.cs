using System;

namespace Microsoft.IdentityModel.Tokens;

internal delegate bool TokenReplayValidator(DateTime? expirationTime, string securityToken, TokenValidationParameters validationParameters);
