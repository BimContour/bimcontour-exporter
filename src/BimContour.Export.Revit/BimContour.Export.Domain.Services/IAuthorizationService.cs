using System;
using System.Net.Http;

namespace BimContour.Export.Domain.Services;

public interface IAuthorizationService
{
	void SetAuthorization(HttpClient client);

	Guid GetCompanyId();

	HttpClient GetAuthorizedHttpClient();
}
