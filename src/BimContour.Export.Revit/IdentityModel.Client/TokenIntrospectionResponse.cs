using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

namespace IdentityModel.Client;

internal class TokenIntrospectionResponse : ProtocolResponse
{
	public bool IsActive => Json.TryGetBoolean("active").Value;

	public IEnumerable<Claim> Claims { get; protected set; }

	protected override Task InitializeAsync(object initializationData = null)
	{
		if (!IsError)
		{
			List<Claim> list = Json.ToClaims("scope").ToList();
			JToken jToken = Json.TryGetValue("scope");
			if (jToken != null)
			{
				if (jToken is JArray jArray)
				{
					foreach (JToken item in jArray)
					{
						list.Add(new Claim("scope", item.ToString()));
					}
				}
				else
				{
					string[] array = jToken.ToString().Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
					foreach (string value in array)
					{
						list.Add(new Claim("scope", value));
					}
				}
			}
			Claims = list;
		}
		else
		{
			Claims = Enumerable.Empty<Claim>();
		}
		return Task.CompletedTask;
	}
}
