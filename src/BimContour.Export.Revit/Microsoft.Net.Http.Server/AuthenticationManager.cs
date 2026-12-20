using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using Microsoft.Extensions.Primitives;

namespace Microsoft.Net.Http.Server;

internal sealed class AuthenticationManager
{
	private static readonly int AuthInfoSize = Marshal.SizeOf<HttpApi.HTTP_SERVER_AUTHENTICATION_INFO>();

	private UrlGroup _urlGroup;

	private AuthenticationSchemes _authSchemes;

	private bool _allowAnonymous = true;

	public AuthenticationSchemes Schemes
	{
		get
		{
			return _authSchemes;
		}
		set
		{
			_authSchemes = value;
			SetUrlGroupSecurity();
		}
	}

	public bool AllowAnonymous
	{
		get
		{
			return _allowAnonymous;
		}
		set
		{
			_allowAnonymous = value;
		}
	}

	internal AuthenticationManager()
	{
	}

	internal void SetUrlGroupSecurity(UrlGroup urlGroup)
	{
		_urlGroup = urlGroup;
		SetUrlGroupSecurity();
	}

	private unsafe void SetUrlGroupSecurity()
	{
		if (_urlGroup != null)
		{
			HttpApi.HTTP_SERVER_AUTHENTICATION_INFO hTTP_SERVER_AUTHENTICATION_INFO = new HttpApi.HTTP_SERVER_AUTHENTICATION_INFO
			{
				Flags = HttpApi.HTTP_FLAGS.HTTP_RECEIVE_REQUEST_FLAG_COPY_BODY
			};
			HttpApi.HTTP_AUTH_TYPES authSchemes = (HttpApi.HTTP_AUTH_TYPES)_authSchemes;
			if (authSchemes != HttpApi.HTTP_AUTH_TYPES.NONE)
			{
				hTTP_SERVER_AUTHENTICATION_INFO.AuthSchemes = authSchemes;
				IntPtr info = new IntPtr(&hTTP_SERVER_AUTHENTICATION_INFO);
				_urlGroup.SetProperty(HttpApi.HTTP_SERVER_PROPERTY.HttpServerAuthenticationProperty, info, (uint)AuthInfoSize);
			}
		}
	}

	internal static IList<string> GenerateChallenges(AuthenticationSchemes authSchemes)
	{
		IList<string> list = new List<string>();
		if (authSchemes == AuthenticationSchemes.None)
		{
			return list;
		}
		if ((authSchemes & AuthenticationSchemes.Kerberos) == AuthenticationSchemes.Kerberos)
		{
			list.Add("Kerberos");
		}
		if ((authSchemes & AuthenticationSchemes.Negotiate) == AuthenticationSchemes.Negotiate)
		{
			list.Add("Negotiate");
		}
		if ((authSchemes & AuthenticationSchemes.NTLM) == AuthenticationSchemes.NTLM)
		{
			list.Add("NTLM");
		}
		if ((authSchemes & AuthenticationSchemes.Basic) == AuthenticationSchemes.Basic)
		{
			list.Add("Basic");
		}
		return list;
	}

	internal void SetAuthenticationChallenge(RequestContext context)
	{
		IList<string> list = GenerateChallenges(context.Response.AuthenticationChallenges);
		if (list.Count > 0)
		{
			context.Response.Headers["WWW-Authenticate"] = StringValues.Concat(context.Response.Headers["WWW-Authenticate"], list.ToArray());
		}
	}
}
