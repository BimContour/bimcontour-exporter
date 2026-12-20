using System;

namespace BimContour.Export.Revit;

public class AuthBlock
{
	public Guid SelectedCompanyId { get; set; }

	public string AccessToken { get; set; }

	public string PersonalAccessToken { get; set; }
}
