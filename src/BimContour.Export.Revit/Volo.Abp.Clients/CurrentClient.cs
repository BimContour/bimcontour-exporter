using System.Security.Principal;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Security.Claims;

namespace Volo.Abp.Clients;

internal class CurrentClient : ICurrentClient, ITransientDependency
{
	private readonly ICurrentPrincipalAccessor _principalAccessor;

	public virtual string? Id => _principalAccessor.Principal?.FindClientId();

	public virtual bool IsAuthenticated => Id != null;

	public CurrentClient(ICurrentPrincipalAccessor principalAccessor)
	{
		_principalAccessor = principalAccessor;
	}
}
