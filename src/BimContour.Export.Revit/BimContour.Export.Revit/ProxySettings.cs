using BimContour.Export.Revit.Enums;

namespace BimContour.Export.Revit;

public class ProxySettings
{
	public bool EnableProxy { get; set; }

	public string ProxyUrl { get; set; }

	public string UserName { get; set; }

	public string Password { get; set; }

	public bool UseSystemCredentials { get; set; }

	public ProxyAuthProvider AuthProvider { get; set; }
}
