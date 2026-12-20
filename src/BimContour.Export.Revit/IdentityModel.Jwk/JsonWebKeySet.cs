using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace IdentityModel.Jwk;

internal class JsonWebKeySet
{
	private List<JsonWebKey> _keys = new List<JsonWebKey>();

	public IList<JsonWebKey> Keys => _keys;

	public JsonWebKeySet()
	{
	}

	public JsonWebKeySet(string json)
	{
		if (string.IsNullOrWhiteSpace(json))
		{
			throw new ArgumentNullException("json");
		}
		JsonWebKeySet jsonWebKeySet = JsonConvert.DeserializeObject<JsonWebKeySet>(json);
		_keys = jsonWebKeySet._keys;
	}
}
