using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace IdentityModel.Jwk;

[JsonObject]
internal class JsonWebKey
{
	private IList<string> _certificateClauses = new List<string>();

	private IList<string> _keyops = new List<string>();

	[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore, NullValueHandling = NullValueHandling.Ignore, PropertyName = "alg", Required = Required.Default)]
	public string Alg { get; set; }

	[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore, NullValueHandling = NullValueHandling.Ignore, PropertyName = "crv", Required = Required.Default)]
	public string Crv { get; set; }

	[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore, NullValueHandling = NullValueHandling.Ignore, PropertyName = "d", Required = Required.Default)]
	public string D { get; set; }

	[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore, NullValueHandling = NullValueHandling.Ignore, PropertyName = "dp", Required = Required.Default)]
	public string DP { get; set; }

	[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore, NullValueHandling = NullValueHandling.Ignore, PropertyName = "dq", Required = Required.Default)]
	public string DQ { get; set; }

	[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore, NullValueHandling = NullValueHandling.Ignore, PropertyName = "e", Required = Required.Default)]
	public string E { get; set; }

	[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore, NullValueHandling = NullValueHandling.Ignore, PropertyName = "k", Required = Required.Default)]
	public string K { get; set; }

	[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore, NullValueHandling = NullValueHandling.Ignore, PropertyName = "key_ops", Required = Required.Default)]
	public IList<string> KeyOps
	{
		get
		{
			return _keyops;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("KeyOps");
			}
			foreach (string item in value)
			{
				_keyops.Add(item);
			}
		}
	}

	[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore, NullValueHandling = NullValueHandling.Ignore, PropertyName = "kid", Required = Required.Default)]
	public string Kid { get; set; }

	[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore, NullValueHandling = NullValueHandling.Ignore, PropertyName = "kty", Required = Required.Default)]
	public string Kty { get; set; }

	[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore, NullValueHandling = NullValueHandling.Ignore, PropertyName = "n", Required = Required.Default)]
	public string N { get; set; }

	[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore, NullValueHandling = NullValueHandling.Ignore, PropertyName = "oth", Required = Required.Default)]
	public IList<string> Oth { get; set; }

	[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore, NullValueHandling = NullValueHandling.Ignore, PropertyName = "p", Required = Required.Default)]
	public string P { get; set; }

	[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore, NullValueHandling = NullValueHandling.Ignore, PropertyName = "q", Required = Required.Default)]
	public string Q { get; set; }

	[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore, NullValueHandling = NullValueHandling.Ignore, PropertyName = "qi", Required = Required.Default)]
	public string QI { get; set; }

	[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore, NullValueHandling = NullValueHandling.Ignore, PropertyName = "use", Required = Required.Default)]
	public string Use { get; set; }

	[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore, NullValueHandling = NullValueHandling.Ignore, PropertyName = "x", Required = Required.Default)]
	public string X { get; set; }

	[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore, NullValueHandling = NullValueHandling.Ignore, PropertyName = "x5c", Required = Required.Default)]
	public IList<string> X5c
	{
		get
		{
			return _certificateClauses;
		}
		set
		{
			foreach (string item in value)
			{
				_certificateClauses.Add(item);
			}
		}
	}

	[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore, NullValueHandling = NullValueHandling.Ignore, PropertyName = "x5t", Required = Required.Default)]
	public string X5t { get; set; }

	[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore, NullValueHandling = NullValueHandling.Ignore, PropertyName = "x5t#S256", Required = Required.Default)]
	public string X5tS256 { get; set; }

	[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore, NullValueHandling = NullValueHandling.Ignore, PropertyName = "x5u", Required = Required.Default)]
	public string X5u { get; set; }

	[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore, NullValueHandling = NullValueHandling.Ignore, PropertyName = "y", Required = Required.Default)]
	public string Y { get; set; }

	public int KeySize
	{
		get
		{
			if (Kty == "RSA")
			{
				return Base64Url.Decode(N).Length * 8;
			}
			if (Kty == "EC")
			{
				return Base64Url.Decode(X).Length * 8;
			}
			if (Kty == "oct")
			{
				return Base64Url.Decode(K).Length * 8;
			}
			return 0;
		}
	}

	public bool HasPrivateKey
	{
		get
		{
			if (Kty == "RSA")
			{
				if (D != null && DP != null && DQ != null && P != null && Q != null)
				{
					return QI != null;
				}
				return false;
			}
			if (Kty == "EC")
			{
				return D != null;
			}
			return false;
		}
	}

	public JsonWebKey()
	{
	}

	public JsonWebKey(string json)
	{
		if (string.IsNullOrWhiteSpace(json))
		{
			throw new ArgumentNullException("json");
		}
		JsonWebKey key = JsonConvert.DeserializeObject<JsonWebKey>(json);
		Copy(key);
	}

	private void Copy(JsonWebKey key)
	{
		Alg = key.Alg;
		Crv = key.Crv;
		D = key.D;
		DP = key.DP;
		DQ = key.DQ;
		E = key.E;
		K = key.K;
		if (key.KeyOps != null)
		{
			_keyops = new List<string>(key.KeyOps);
		}
		Kid = key.Kid;
		Kty = key.Kty;
		N = key.N;
		Oth = key.Oth;
		P = key.P;
		Q = key.Q;
		QI = key.QI;
		Use = key.Use;
		if (key.X5c != null)
		{
			_certificateClauses = new List<string>(key.X5c);
		}
		X5t = key.X5t;
		X5tS256 = key.X5tS256;
		X5u = key.X5u;
		X = key.X;
		Y = key.Y;
	}
}
