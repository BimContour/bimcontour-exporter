using System;
using System.Threading.Tasks;

namespace IdentityModel.Client;

internal interface IDiscoveryCache
{
	TimeSpan CacheDuration { get; set; }

	Task<DiscoveryDocumentResponse> GetAsync();

	void Refresh();
}
