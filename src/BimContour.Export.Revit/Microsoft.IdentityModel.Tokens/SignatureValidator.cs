namespace Microsoft.IdentityModel.Tokens;

internal delegate SecurityToken SignatureValidator(string token, TokenValidationParameters validationParameters);
