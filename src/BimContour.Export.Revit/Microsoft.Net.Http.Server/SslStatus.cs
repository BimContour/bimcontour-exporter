namespace Microsoft.Net.Http.Server;

internal enum SslStatus : byte
{
	Insecure,
	NoClientCert,
	ClientCert
}
