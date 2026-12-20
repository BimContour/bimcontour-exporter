using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using IdentityModel.Internal;

namespace IdentityModel.Client;

internal class ProtocolRequest : HttpRequestMessage
{
	public string Address { get; set; }

	public string ClientId { get; set; }

	public string ClientSecret { get; set; }

	public ClientAssertion ClientAssertion { get; set; } = new ClientAssertion();

	public ClientCredentialStyle ClientCredentialStyle { get; set; } = ClientCredentialStyle.PostBody;

	public BasicAuthenticationHeaderStyle AuthorizationHeaderStyle { get; set; }

	public IDictionary<string, string> Parameters { get; set; } = new Dictionary<string, string>();

	public ProtocolRequest()
	{
		Headers.Accept.Clear();
		Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
	}

	public ProtocolRequest Clone()
	{
		return Clone<ProtocolRequest>();
	}

	public T Clone<T>() where T : ProtocolRequest, new()
	{
		T val = new T
		{
			RequestUri = RequestUri,
			Version = Version,
			Method = Method,
			Address = Address,
			AuthorizationHeaderStyle = AuthorizationHeaderStyle,
			ClientAssertion = ClientAssertion,
			ClientCredentialStyle = ClientCredentialStyle,
			ClientId = ClientId,
			ClientSecret = ClientSecret,
			Parameters = new Dictionary<string, string>()
		};
		if (Parameters != null)
		{
			foreach (KeyValuePair<string, string> parameter in Parameters)
			{
				val.Parameters.Add(parameter);
			}
		}
		val.Headers.Clear();
		foreach (KeyValuePair<string, IEnumerable<string>> header in Headers)
		{
			val.Headers.TryAddWithoutValidation(header.Key, header.Value);
		}
		if (Properties != null && Properties.Any())
		{
			foreach (KeyValuePair<string, object> property in Properties)
			{
				val.Properties.Add(property);
			}
		}
		return val;
	}

	public void Prepare()
	{
		if (ClientId.IsPresent())
		{
			if (ClientCredentialStyle == ClientCredentialStyle.AuthorizationHeader)
			{
				if (AuthorizationHeaderStyle == BasicAuthenticationHeaderStyle.Rfc6749)
				{
					this.SetBasicAuthenticationOAuth(ClientId, ClientSecret ?? "");
				}
				else
				{
					if (AuthorizationHeaderStyle != BasicAuthenticationHeaderStyle.Rfc2617)
					{
						throw new InvalidOperationException("Unsupported basic authentication header style");
					}
					this.SetBasicAuthentication(ClientId, ClientSecret ?? "");
				}
			}
			else
			{
				if (ClientCredentialStyle != ClientCredentialStyle.PostBody)
				{
					throw new InvalidOperationException("Unsupported client credential style");
				}
				Parameters.AddRequired("client_id", ClientId);
				Parameters.AddOptional("client_secret", ClientSecret);
			}
		}
		if (ClientAssertion != null && ClientAssertion.Type != null && ClientAssertion.Value != null)
		{
			Parameters.AddOptional("client_assertion_type", ClientAssertion.Type);
			Parameters.AddOptional("client_assertion", ClientAssertion.Value);
		}
		if (Address.IsPresent())
		{
			RequestUri = new Uri(Address);
		}
		if (Parameters.Any())
		{
			Content = new FormUrlEncodedContent(Parameters);
		}
	}
}
