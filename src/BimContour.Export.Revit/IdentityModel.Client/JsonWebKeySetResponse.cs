using System.Threading.Tasks;
using IdentityModel.Jwk;

namespace IdentityModel.Client;

internal class JsonWebKeySetResponse : ProtocolResponse
{
	public JsonWebKeySet KeySet { get; set; }

	protected override Task InitializeAsync(object initializationData = null)
	{
		if (!HttpResponse.IsSuccessStatusCode)
		{
			ErrorMessage = initializationData as string;
		}
		else
		{
			KeySet = new JsonWebKeySet(Raw);
		}
		return Task.CompletedTask;
	}
}
