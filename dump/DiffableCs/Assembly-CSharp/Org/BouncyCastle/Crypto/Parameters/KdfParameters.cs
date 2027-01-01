namespace Org.BouncyCastle.Crypto.Parameters;

public class KdfParameters : IDerivationParameters
{
	private byte[] iv; //Field offset: 0x10
	private byte[] shared; //Field offset: 0x18

	public KdfParameters(byte[] shared, byte[] iv) { }

	public byte[] GetIV() { }

	public byte[] GetSharedSecret() { }

}
