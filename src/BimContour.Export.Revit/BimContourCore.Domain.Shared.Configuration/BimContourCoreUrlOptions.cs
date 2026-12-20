using System.ComponentModel.DataAnnotations;

namespace BimContourCore.Domain.Shared.Configuration;

internal class BimContourCoreUrlOptions
{
	public const string Section = "UrlOptions";

	[Required(ErrorMessage = "Set AUTH_SERVER or UrlOptions__AuthServer environment variables or UrlOptions.AuthServer configuration property. Property represents the bimcontour-auth server URL")]
	public string AuthServer { get; set; }

	[Required(ErrorMessage = "Set bimcontour_SERVER or UrlOptions__BimContourCoreServer environment variables or UrlOptions.BimContourCoreServer configuration property. Property represents the bimcontour server URL")]
	public string BimContourCoreServer { get; set; }

	public string CacheServer { get; set; }
}
