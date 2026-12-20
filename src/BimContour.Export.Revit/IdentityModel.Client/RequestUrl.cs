using System.Collections.Generic;
using System.Linq;
using IdentityModel.Internal;

namespace IdentityModel.Client;

internal class RequestUrl
{
	private readonly string _baseUrl;

	public RequestUrl(string baseUrl)
	{
		_baseUrl = baseUrl;
	}

	public string Create(object values)
	{
		Dictionary<string, string> dictionary = ValuesHelper.ObjectToDictionary(values);
		if (dictionary == null || !dictionary.Any())
		{
			return _baseUrl;
		}
		return QueryHelpers.AddQueryString(_baseUrl, dictionary);
	}
}
