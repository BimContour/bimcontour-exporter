namespace Microsoft.IdentityModel.Tokens;

internal delegate string IssuerValidator(string issuer, SecurityToken securityToken, TokenValidationParameters validationParameters);
