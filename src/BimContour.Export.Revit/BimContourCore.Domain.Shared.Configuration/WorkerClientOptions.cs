using System.ComponentModel.DataAnnotations;

namespace BimContourCore.Domain.Shared.Configuration;

internal sealed class WorkerClientOptions
{
	public const string Section = "WorkerClientOptions";

	[Required]
	public string ClientId { get; set; } = "BimContourCoreWorker";

	[Required]
	public string ClientSecret { get; set; } = "3g43gfe5";

	public string Scope { get; set; } = "IdentityServerApi BimContourCore.Server";
}
