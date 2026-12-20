using System.Threading;
using System.Threading.Tasks;

namespace IdentityModel.OidcClient.Browser;

internal interface IBrowser
{
	Task<BrowserResult> InvokeAsync(BrowserOptions options, CancellationToken cancellationToken = default(CancellationToken));
}
