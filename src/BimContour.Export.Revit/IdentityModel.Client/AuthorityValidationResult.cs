using System;

namespace IdentityModel.Client;

internal struct AuthorityValidationResult
{
	public static readonly AuthorityValidationResult SuccessResult = new AuthorityValidationResult(success: true, null);

	public string ErrorMessage { get; }

	public bool Success { get; }

	private AuthorityValidationResult(bool success, string message)
	{
		if (!success && string.IsNullOrEmpty(message))
		{
			throw new ArgumentException("A message must be provided if success=false.", "message");
		}
		ErrorMessage = message;
		Success = success;
	}

	public static AuthorityValidationResult CreateError(string message)
	{
		return new AuthorityValidationResult(success: false, message);
	}

	public override string ToString()
	{
		if (!Success)
		{
			return ErrorMessage;
		}
		return "success";
	}
}
