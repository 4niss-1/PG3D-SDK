namespace Org.BouncyCastle.Crypto.Parameters;

public class Iso18033KdfParameters : IDerivationParameters
{
	private byte[] seed; //Field offset: 0x10

	public Iso18033KdfParameters(byte[] seed) { }

	public byte[] GetSeed() { }

}
