using System.Collections.Generic;
using System.Linq;
using IdentityModel.Jwk;
using Newtonsoft.Json;

namespace IdentityModel.Client;

internal class DynamicClientRegistrationDocument
{
	[JsonProperty(PropertyName = "redirect_uris", DefaultValueHandling = DefaultValueHandling.Ignore, NullValueHandling = NullValueHandling.Ignore, Required = Required.Default)]
	public ICollection<string> RedirectUris { get; set; } = new HashSet<string>();

	[JsonProperty(PropertyName = "response_types", DefaultValueHandling = DefaultValueHandling.Ignore, NullValueHandling = NullValueHandling.Ignore, Required = Required.Default)]
	public ICollection<string> ResponseTypes { get; set; } = new HashSet<string>();

	[JsonProperty(PropertyName = "grant_types", DefaultValueHandling = DefaultValueHandling.Ignore, NullValueHandling = NullValueHandling.Ignore, Required = Required.Default)]
	public ICollection<string> GrantTypes { get; set; } = new HashSet<string>();

	[JsonProperty(PropertyName = "application_type", DefaultValueHandling = DefaultValueHandling.Ignore, NullValueHandling = NullValueHandling.Ignore, Required = Required.Default)]
	public string ApplicationType { get; set; }

	[JsonProperty(PropertyName = "contacts", DefaultValueHandling = DefaultValueHandling.Ignore, NullValueHandling = NullValueHandling.Ignore, Required = Required.Default)]
	public ICollection<string> Contacts { get; set; } = new HashSet<string>();

	[JsonProperty(PropertyName = "client_name", DefaultValueHandling = DefaultValueHandling.Ignore, NullValueHandling = NullValueHandling.Ignore, Required = Required.Default)]
	public string ClientName { get; set; }

	[JsonProperty(PropertyName = "logo_uri", DefaultValueHandling = DefaultValueHandling.Ignore, NullValueHandling = NullValueHandling.Ignore, Required = Required.Default)]
	public string LogoUri { get; set; }

	[JsonProperty(PropertyName = "client_uri", DefaultValueHandling = DefaultValueHandling.Ignore, NullValueHandling = NullValueHandling.Ignore, Required = Required.Default)]
	public string ClientUri { get; set; }

	[JsonProperty(PropertyName = "policy_uri", DefaultValueHandling = DefaultValueHandling.Ignore, NullValueHandling = NullValueHandling.Ignore, Required = Required.Default)]
	public string PolicyUri { get; set; }

	[JsonProperty(PropertyName = "tos_uri", DefaultValueHandling = DefaultValueHandling.Ignore, NullValueHandling = NullValueHandling.Ignore, Required = Required.Default)]
	public string TosUri { get; set; }

	[JsonProperty(PropertyName = "jwks_uri", DefaultValueHandling = DefaultValueHandling.Ignore, NullValueHandling = NullValueHandling.Ignore, Required = Required.Default)]
	public string JwksUri { get; set; }

	[JsonProperty(PropertyName = "jwks", DefaultValueHandling = DefaultValueHandling.Ignore, NullValueHandling = NullValueHandling.Ignore, Required = Required.Default)]
	public JsonWebKeySet Jwks { get; set; }

	[JsonProperty(PropertyName = "sector_identifier_uri", DefaultValueHandling = DefaultValueHandling.Ignore, NullValueHandling = NullValueHandling.Ignore, Required = Required.Default)]
	public string SectorIdentifierUri { get; set; }

	[JsonProperty(PropertyName = "subject_type", DefaultValueHandling = DefaultValueHandling.Ignore, NullValueHandling = NullValueHandling.Ignore, Required = Required.Default)]
	public string SubjectType { get; set; }

	[JsonProperty(PropertyName = "id_token_signed_response_alg", DefaultValueHandling = DefaultValueHandling.Ignore, NullValueHandling = NullValueHandling.Ignore, Required = Required.Default)]
	public string IdentityTokenSignedResponseAlgorithm { get; set; }

	[JsonProperty(PropertyName = "id_token_encrypted_response_alg", DefaultValueHandling = DefaultValueHandling.Ignore, NullValueHandling = NullValueHandling.Ignore, Required = Required.Default)]
	public string IdentityTokenEncryptedResponseAlgorithm { get; set; }

	[JsonProperty(PropertyName = "id_token_encrypted_response_enc", DefaultValueHandling = DefaultValueHandling.Ignore, NullValueHandling = NullValueHandling.Ignore, Required = Required.Default)]
	public string IdentityTokenEncryptedResponseEncryption { get; set; }

	[JsonProperty(PropertyName = "userinfo_signed_response_alg", DefaultValueHandling = DefaultValueHandling.Ignore, NullValueHandling = NullValueHandling.Ignore, Required = Required.Default)]
	public string UserinfoSignedResponseAlgorithm { get; set; }

	[JsonProperty(PropertyName = "userinfo_encrypted_response_alg", DefaultValueHandling = DefaultValueHandling.Ignore, NullValueHandling = NullValueHandling.Ignore, Required = Required.Default)]
	public string UserInfoEncryptedResponseAlgorithm { get; set; }

	[JsonProperty(PropertyName = "userinfo_encrypted_response_enc", DefaultValueHandling = DefaultValueHandling.Ignore, NullValueHandling = NullValueHandling.Ignore, Required = Required.Default)]
	public string UserinfoEncryptedResponseEncryption { get; set; }

	[JsonProperty(PropertyName = "request_object_signing_alg", DefaultValueHandling = DefaultValueHandling.Ignore, NullValueHandling = NullValueHandling.Ignore, Required = Required.Default)]
	public string RequestObjectSigningAlgorithm { get; set; }

	[JsonProperty(PropertyName = "request_object_encryption_alg", DefaultValueHandling = DefaultValueHandling.Ignore, NullValueHandling = NullValueHandling.Ignore, Required = Required.Default)]
	public string RequestObjectEncryptionAlgorithm { get; set; }

	[JsonProperty(PropertyName = "request_object_encryption_enc", DefaultValueHandling = DefaultValueHandling.Ignore, NullValueHandling = NullValueHandling.Ignore, Required = Required.Default)]
	public string RequestObjectEncryptionEncryption { get; set; }

	[JsonProperty(PropertyName = "token_endpoint_auth_method", DefaultValueHandling = DefaultValueHandling.Ignore, NullValueHandling = NullValueHandling.Ignore, Required = Required.Default)]
	public string TokenEndpointAuthenticationMethod { get; set; }

	[JsonProperty(PropertyName = "token_endpoint_auth_signing_alg", DefaultValueHandling = DefaultValueHandling.Ignore, NullValueHandling = NullValueHandling.Ignore, Required = Required.Default)]
	public string TokenEndpointAuthenticationSigningAlgorithm { get; set; }

	[JsonProperty(PropertyName = "default_max_age", DefaultValueHandling = DefaultValueHandling.Ignore, NullValueHandling = NullValueHandling.Ignore, Required = Required.Default)]
	public int DefaultMaxAge { get; set; }

	[JsonProperty(PropertyName = "require_auth_time", DefaultValueHandling = DefaultValueHandling.Ignore, NullValueHandling = NullValueHandling.Ignore, Required = Required.Default)]
	public bool RequireAuthenticationTime { get; set; }

	[JsonProperty(PropertyName = "default_acr_values", DefaultValueHandling = DefaultValueHandling.Ignore, NullValueHandling = NullValueHandling.Ignore, Required = Required.Default)]
	public ICollection<string> DefaultAcrValues { get; set; } = new HashSet<string>();

	[JsonProperty(PropertyName = "initiate_login_uri", DefaultValueHandling = DefaultValueHandling.Ignore, NullValueHandling = NullValueHandling.Ignore, Required = Required.Default)]
	public string InitiateLoginUri { get; set; }

	[JsonProperty(PropertyName = "request_uris", DefaultValueHandling = DefaultValueHandling.Ignore, NullValueHandling = NullValueHandling.Ignore, Required = Required.Default)]
	public ICollection<string> RequestUris { get; set; } = new HashSet<string>();

	public bool ShouldSerializeRequestUris()
	{
		return RequestUris.Any();
	}

	public bool ShouldSerializeDefaultAcrValues()
	{
		return DefaultAcrValues.Any();
	}

	public bool ShouldSerializeResponseTypes()
	{
		return ResponseTypes.Any();
	}

	public bool ShouldSerializeGrantTypes()
	{
		return GrantTypes.Any();
	}

	public bool ShouldSerializeContacts()
	{
		return Contacts.Any();
	}
}
