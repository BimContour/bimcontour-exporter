namespace Microsoft.IdentityModel.Tokens;

internal delegate bool IssuerSigningKeyValidator(SecurityKey securityKey, SecurityToken securityToken, TokenValidationParameters validationParameters);
