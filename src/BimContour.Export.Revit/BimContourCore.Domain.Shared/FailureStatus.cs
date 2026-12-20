namespace BimContourCore.Domain.Shared;

internal class FailureStatus
{
	public bool IsFailure { get; set; }

	public string Message { get; set; }

	public FailureStatus(bool isFailure, string message)
	{
		IsFailure = isFailure;
		Message = message;
	}
}
