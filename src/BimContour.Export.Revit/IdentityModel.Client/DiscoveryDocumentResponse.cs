using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using IdentityModel.Internal;
using IdentityModel.Jwk;
using Newtonsoft.Json.Linq;

namespace IdentityModel.Client;

internal class DiscoveryDocumentResponse : ProtocolResponse
{
	public DiscoveryPolicy Policy { get; set; }

	public JsonWebKeySet KeySet { get; set; }

	public string Issuer => TryGetString("issuer");

	public string AuthorizeEndpoint => TryGetString("authorization_endpoint");

	public string TokenEndpoint => TryGetString("token_endpoint");

	public string UserInfoEndpoint => TryGetString("userinfo_endpoint");

	public string IntrospectionEndpoint => TryGetString("introspection_endpoint");

	public string RevocationEndpoint => TryGetString("revocation_endpoint");

	public string DeviceAuthorizationEndpoint => TryGetString("device_authorization_endpoint");

	public string JwksUri => TryGetString("jwks_uri");

	public string EndSessionEndpoint => TryGetString("end_session_endpoint");

	public string CheckSessionIframe => TryGetString("check_session_iframe");

	public string RegistrationEndpoint => TryGetString("registration_endpoint");

	public bool? FrontChannelLogoutSupported => TryGetBoolean("frontchannel_logout_supported");

	public bool? FrontChannelLogoutSessionSupported => TryGetBoolean("frontchannel_logout_session_supported");

	public IEnumerable<string> GrantTypesSupported => TryGetStringArray("grant_types_supported");

	public IEnumerable<string> CodeChallengeMethodsSupported => TryGetStringArray("code_challenge_methods_supported");

	public IEnumerable<string> ScopesSupported => TryGetStringArray("scopes_supported");

	public IEnumerable<string> SubjectTypesSupported => TryGetStringArray("subject_types_supported");

	public IEnumerable<string> ResponseModesSupported => TryGetStringArray("response_modes_supported");

	public IEnumerable<string> ResponseTypesSupported => TryGetStringArray("response_types_supported");

	public IEnumerable<string> ClaimsSupported => TryGetStringArray("claims_supported");

	public IEnumerable<string> TokenEndpointAuthenticationMethodsSupported => TryGetStringArray("token_endpoint_auth_methods_supported");

	protected override Task InitializeAsync(object initializationData = null)
	{
		if (!HttpResponse.IsSuccessStatusCode)
		{
			ErrorMessage = initializationData as string;
			return Task.CompletedTask;
		}
		Policy = (initializationData as DiscoveryPolicy) ?? new DiscoveryPolicy();
		string text = Validate(Policy);
		if (text.IsPresent())
		{
			Json = null;
			ErrorType = ResponseErrorType.PolicyViolation;
			ErrorMessage = text;
		}
		return Task.CompletedTask;
	}

	public JToken TryGetValue(string name)
	{
		return Json.TryGetValue(name);
	}

	public string TryGetString(string name)
	{
		return Json.TryGetString(name);
	}

	public bool? TryGetBoolean(string name)
	{
		return Json.TryGetBoolean(name);
	}

	public IEnumerable<string> TryGetStringArray(string name)
	{
		return Json.TryGetStringArray(name);
	}

	private string Validate(DiscoveryPolicy policy)
	{
		if (policy.ValidateIssuerName)
		{
			AuthorityValidationResult authorityValidationResult = (policy.AuthorityValidationStrategy ?? DiscoveryPolicy.DefaultAuthorityValidationStrategy).IsIssuerNameValid(Issuer, policy.Authority);
			if (!authorityValidationResult.Success)
			{
				return authorityValidationResult.ErrorMessage;
			}
		}
		string text = ValidateEndpoints(Json, policy);
		if (text.IsPresent())
		{
			return text;
		}
		return string.Empty;
	}

	public bool ValidateIssuerName(string issuer, string authority)
	{
		return DiscoveryPolicy.DefaultAuthorityValidationStrategy.IsIssuerNameValid(issuer, authority).Success;
	}

	public bool ValidateIssuerName(string issuer, string authority, StringComparison nameComparison)
	{
		return new StringComparisonAuthorityValidationStrategy(nameComparison).IsIssuerNameValid(issuer, authority).Success;
	}

	private bool ValidateIssuerName(string issuer, string authority, IAuthorityValidationStrategy validationStrategy)
	{
		return validationStrategy.IsIssuerNameValid(issuer, authority).Success;
	}

	public string ValidateEndpoints(JObject json, DiscoveryPolicy policy)
	{
		HashSet<string> hashSet = new HashSet<string>(policy.AdditionalEndpointBaseAddresses.Select((string e) => new Uri(e).Authority)) { new Uri(policy.Authority).Authority };
		HashSet<string> expectedAuthority = new HashSet<string>(policy.AdditionalEndpointBaseAddresses) { policy.Authority };
		foreach (KeyValuePair<string, JToken> item in json)
		{
			if (!item.Key.EndsWith("endpoint", StringComparison.OrdinalIgnoreCase) && !item.Key.Equals("jwks_uri", StringComparison.OrdinalIgnoreCase) && !item.Key.Equals("check_session_iframe", StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			string text = item.Value.ToString();
			if (!Uri.TryCreate(text, UriKind.Absolute, out var result))
			{
				return "Malformed endpoint: " + text;
			}
			if (!DiscoveryEndpoint.IsValidScheme(result))
			{
				return "Malformed endpoint: " + text;
			}
			if (!DiscoveryEndpoint.IsSecureScheme(result, policy))
			{
				return "Endpoint does not use HTTPS: " + text;
			}
			if (!policy.ValidateEndpoints || policy.EndpointValidationExcludeList.Contains(item.Key))
			{
				continue;
			}
			bool flag = false;
			foreach (string item2 in hashSet)
			{
				if (string.Equals(item2, result.Authority))
				{
					flag = true;
				}
			}
			if (!flag)
			{
				return "Endpoint is on a different host than authority: " + text;
			}
			AuthorityValidationResult authorityValidationResult = (policy.AuthorityValidationStrategy ?? DiscoveryPolicy.DefaultAuthorityValidationStrategy).IsEndpointValid(text, expectedAuthority);
			if (!authorityValidationResult.Success)
			{
				return authorityValidationResult.ErrorMessage;
			}
		}
		if (policy.RequireKeySet && string.IsNullOrWhiteSpace(JwksUri))
		{
			return "Keyset is missing";
		}
		return string.Empty;
	}
}
