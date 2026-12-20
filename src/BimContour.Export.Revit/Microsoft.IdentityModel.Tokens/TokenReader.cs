namespace Microsoft.IdentityModel.Tokens;

internal delegate SecurityToken TokenReader(string token, TokenValidationParameters validationParameters);
