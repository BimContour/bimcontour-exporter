using System;
using System.Security.Claims;
using System.Threading;

namespace Volo.Abp.Security.Claims;

internal abstract class CurrentPrincipalAccessorBase : ICurrentPrincipalAccessor
{
	private readonly AsyncLocal<ClaimsPrincipal?> _currentPrincipal = new AsyncLocal<ClaimsPrincipal>();

	public ClaimsPrincipal Principal => _currentPrincipal.Value ?? GetClaimsPrincipal();

	protected abstract ClaimsPrincipal GetClaimsPrincipal();

	public virtual IDisposable Change(ClaimsPrincipal principal)
	{
		return SetCurrent(principal);
	}

	private IDisposable SetCurrent(ClaimsPrincipal principal)
	{
		ClaimsPrincipal value = _currentPrincipal.Value;
		_currentPrincipal.Value = principal;
		return new DisposeAction<(AsyncLocal<ClaimsPrincipal>, ClaimsPrincipal)>(((AsyncLocal<ClaimsPrincipal?>, ClaimsPrincipal?) state) =>
		{
			(AsyncLocal<ClaimsPrincipal?>, ClaimsPrincipal?) tuple = state;
			AsyncLocal<ClaimsPrincipal> item = tuple.Item1;
			ClaimsPrincipal item2 = tuple.Item2;
			item.Value = item2;
		}, (_currentPrincipal, value));
	}
}
