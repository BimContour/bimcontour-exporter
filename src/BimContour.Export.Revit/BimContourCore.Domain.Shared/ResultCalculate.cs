namespace BimContourCore.Domain.Shared;

internal class ResultCalculate
{
	public bool IsFailure { get; set; }

	public string Value { get; set; }

	public ResultCalculate(bool isFailure, string value)
	{
		IsFailure = isFailure;
		Value = value;
	}
}
