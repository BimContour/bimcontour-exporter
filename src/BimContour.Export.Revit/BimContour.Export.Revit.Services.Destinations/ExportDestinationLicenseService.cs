using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using BimContour.Export.Domain.Companies;
using BimContour.Export.Revit.Models.Destinations;
using NLog;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace BimContour.Export.Revit.Services.Destinations;

public static class ExportDestinationLicenseService
{
	private static readonly ILogger Logger = LogManager.LogFactory.GetCurrentClassLogger();

	public static AvailableExportServices Resolve()
	{
		AvailableExportServices availableExportServices = new AvailableExportServices();
		CompanyDto companyDto = AuthManager.Instance?.SelectedCompany;
		if (companyDto == null)
		{
			return availableExportServices;
		}
		if (companyDto.IsPersonal)
		{
			return availableExportServices;
		}
		try
		{
			List<string> source = FetchLicensedServiceNames(companyDto.Id);
			availableExportServices.Value = source.Any((string s) => string.Equals(s, "value", StringComparison.OrdinalIgnoreCase));
			availableExportServices.Control = source.Any((string s) => string.Equals(s, "control", StringComparison.OrdinalIgnoreCase));
		}
		catch (Exception exception)
		{
			Logger.Warn(exception, "Failed to resolve export destination licenses; showing Value+Control");
		}
		return availableExportServices;
	}

	private static List<string> FetchLicensedServiceNames(Guid companyId)
	{
		using HttpClient httpClient = new HttpClient
		{
			Timeout = TimeSpan.FromSeconds(30.0)
		};
		AuthManager.Instance.SetAuthorization(httpClient);
		string requestUri = $"{BimContourCoreUrls.Instance.GetAuthorityServer()}/api/app/company/{companyId}";
		HttpResponseMessage result = httpClient.GetAsync(requestUri).GetAwaiter().GetResult();
		if (!result.IsSuccessStatusCode)
		{
			Logger.Warn("Company details request failed: {0}", result.StatusCode);
			return new List<string>();
		}
		if (!(JToken.Parse(result.Content.ReadAsStringAsync().GetAwaiter().GetResult())["licenses"] is JArray { Count: not 0 } jArray))
		{
			return new List<string>();
		}
		DateTime utcNow = DateTime.UtcNow;
		List<Guid> list = new List<Guid>();
		foreach (JToken item in jArray)
		{
			DateTime dateTime = item.Value<DateTime?>("startDateTimeUtc") ?? DateTime.MinValue;
			DateTime dateTime2 = item.Value<DateTime?>("endDateTimeUtc") ?? DateTime.MaxValue;
			if (!(dateTime > utcNow) && !(dateTime2 < utcNow))
			{
				JToken jToken = item["licenseId"] ?? item["id"];
				if (jToken != null && Guid.TryParse(jToken.ToString(), out var result2))
				{
					list.Add(result2);
				}
			}
		}
		if (list.Count == 0)
		{
			return new List<string>();
		}
		using StringContent content = new StringContent(JsonConvert.SerializeObject(new
		{
			ids = list
		}), Encoding.UTF8, "application/json");
		string requestUri2 = BimContourCoreUrls.Instance.GetAuthorityServer() + "/api/app/bimcontourLicense/getByIds";
		HttpResponseMessage result3 = httpClient.PostAsync(requestUri2, content).GetAwaiter().GetResult();
		if (!result3.IsSuccessStatusCode)
		{
			Logger.Warn("getByIds licenses failed: {0}", result3.StatusCode);
			return new List<string>();
		}
		return (from x in JArray.Parse(result3.Content.ReadAsStringAsync().GetAwaiter().GetResult()).SelectMany((JToken x) => (x["services"] as JArray) ?? new JArray())
			select x?.ToString() into x
			where !string.IsNullOrWhiteSpace(x)
			select x).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
	}
}
