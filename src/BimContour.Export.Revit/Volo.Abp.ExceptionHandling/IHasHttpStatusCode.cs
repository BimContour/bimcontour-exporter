namespace Volo.Abp.ExceptionHandling;

internal interface IHasHttpStatusCode
{
	int HttpStatusCode { get; }
}
