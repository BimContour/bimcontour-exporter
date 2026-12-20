using System.ComponentModel.DataAnnotations;

namespace BimContourCore.Domain.Shared.Configuration;

internal sealed class BackgroundClientOptions
{
	public const string Section = "BackgroundClientOptions";

	[Required]
	public string ClientId { get; set; } = "BimContourCoreBackgroundServiceClient";

	[Required]
	public string ClientSecret { get; set; } = "65a0fb49b384";

	public string Scope { get; set; } = "BimContourCore.Background";
}
