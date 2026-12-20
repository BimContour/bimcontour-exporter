namespace IdentityModel.Client;

internal class DiscoveryDocumentRequest : ProtocolRequest
{
	public DiscoveryPolicy Policy { get; set; } = new DiscoveryPolicy();
}
