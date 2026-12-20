using System;

namespace Microsoft.Net.Http.Server;

[Flags]
internal enum SchProtocols
{
	Zero = 0,
	PctClient = 2,
	PctServer = 1,
	Pct = PctClient | PctServer,
	Ssl2Client = 8,
	Ssl2Server = 4,
	Ssl2 = Ssl2Client | Ssl2Server,
	Ssl3Client = 0x20,
	Ssl3Server = 0x10,
	Ssl3 = Ssl3Client | Ssl3Server,
	Tls10Client = 0x80,
	Tls10Server = 0x40,
	Tls10 = Tls10Client | Tls10Server,
	Tls11Client = 0x200,
	Tls11Server = 0x100,
	Tls11 = Tls11Client | Tls11Server,
	Tls12Client = 0x800,
	Tls12Server = 0x400,
	Tls12 = Tls12Client | Tls12Server,
	Ssl3Tls = Ssl3 | Tls10,
	UniClient = int.MinValue,
	UniServer = 0x40000000,
	Unified = UniClient | UniServer,
	ClientMask = UniClient | PctClient | Ssl2Client | Ssl3Client | Tls10Client | Tls11Client | Tls12Client,
	ServerMask = PctServer | Ssl2Server | Ssl3Server | Tls10Server | Tls11Server | Tls12Server | UniServer
}
