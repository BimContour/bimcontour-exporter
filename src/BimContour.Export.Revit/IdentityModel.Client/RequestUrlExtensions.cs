using System.Collections.Generic;
using IdentityModel.Internal;

namespace IdentityModel.Client;

internal static class RequestUrlExtensions
{
	public static string Create(this RequestUrl request, object values)
	{
		return request.Create(ValuesHelper.ObjectToDictionary(values));
	}

	public static string CreateAuthorizeUrl(this RequestUrl request, string clientId, string responseType, string scope = null, string redirectUri = null, string state = null, string nonce = null, string loginHint = null, string acrValues = null, string prompt = null, string responseMode = null, string codeChallenge = null, string codeChallengeMethod = null, string display = null, int? maxAge = null, string uiLocales = null, string idTokenHint = null, object extra = null)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>
		{
			{ "client_id", clientId },
			{ "response_type", responseType }
		};
		dictionary.AddOptional("scope", scope);
		dictionary.AddOptional("redirect_uri", redirectUri);
		dictionary.AddOptional("state", state);
		dictionary.AddOptional("nonce", nonce);
		dictionary.AddOptional("login_hint", loginHint);
		dictionary.AddOptional("acr_values", acrValues);
		dictionary.AddOptional("prompt", prompt);
		dictionary.AddOptional("response_mode", responseMode);
		dictionary.AddOptional("code_challenge", codeChallenge);
		dictionary.AddOptional("code_challenge_method", codeChallengeMethod);
		dictionary.AddOptional("display", display);
		dictionary.AddOptional("max_age", maxAge?.ToString());
		dictionary.AddOptional("ui_locales", uiLocales);
		dictionary.AddOptional("id_token_hint", idTokenHint);
		return request.Create(ValuesHelper.Merge(dictionary, ValuesHelper.ObjectToDictionary(extra)));
	}

	public static string CreateEndSessionUrl(this RequestUrl request, string idTokenHint = null, string postLogoutRedirectUri = null, string state = null, object extra = null)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.AddOptional("id_token_hint", idTokenHint);
		dictionary.AddOptional("post_logout_redirect_uri", postLogoutRedirectUri);
		dictionary.AddOptional("state", state);
		return request.Create(ValuesHelper.Merge(dictionary, ValuesHelper.ObjectToDictionary(extra)));
	}
}
