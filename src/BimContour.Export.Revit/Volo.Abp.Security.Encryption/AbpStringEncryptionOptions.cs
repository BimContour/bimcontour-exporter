using System.Text;

namespace Volo.Abp.Security.Encryption;

internal class AbpStringEncryptionOptions
{
	public int Keysize { get; set; }

	public string DefaultPassPhrase { get; set; }

	public byte[] InitVectorBytes { get; set; }

	public byte[] DefaultSalt { get; set; }

	public AbpStringEncryptionOptions()
	{
		Keysize = 256;
		DefaultPassPhrase = "gsKnGZ041HLL4IM8";
		InitVectorBytes = Encoding.ASCII.GetBytes("jkE49230Tf093b42");
		DefaultSalt = Encoding.ASCII.GetBytes("hgt!16kl");
	}
}
