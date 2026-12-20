namespace Volo.Abp.Clients;

internal interface ICurrentClient
{
	string? Id { get; }

	bool IsAuthenticated { get; }
}
