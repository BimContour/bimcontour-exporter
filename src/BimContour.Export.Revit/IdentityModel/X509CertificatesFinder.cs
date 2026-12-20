using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Security.Cryptography.X509Certificates;

namespace IdentityModel;

[EditorBrowsable(EditorBrowsableState.Never)]
internal class X509CertificatesFinder
{
	private readonly StoreLocation _location;

	private readonly StoreName _name;

	private readonly X509FindType _findType;

	public X509CertificatesFinder(StoreLocation location, StoreName name, X509FindType findType)
	{
		_location = location;
		_name = name;
		_findType = findType;
	}

	public IEnumerable<X509Certificate2> Find(object findValue, bool validOnly = true)
	{
		using X509Store x509Store = new X509Store(_name, _location);
		x509Store.Open(OpenFlags.ReadOnly);
		return x509Store.Certificates.Find(_findType, findValue, validOnly).Cast<X509Certificate2>();
	}
}
