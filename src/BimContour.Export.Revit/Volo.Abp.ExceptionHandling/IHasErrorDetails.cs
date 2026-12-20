namespace Volo.Abp.ExceptionHandling;

internal interface IHasErrorDetails
{
	string? Details { get; }
}
