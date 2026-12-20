namespace Volo.Abp.ExceptionHandling;

internal interface IHasErrorCode
{
	string? Code { get; }
}
