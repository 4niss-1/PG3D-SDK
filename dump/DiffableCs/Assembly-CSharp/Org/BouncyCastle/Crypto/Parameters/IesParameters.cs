namespace Org.BouncyCastle.Crypto.Parameters;

public class IesParameters : ICipherParameters
{
	private byte[] derivation; //Field offset: 0x10
	private byte[] encoding; //Field offset: 0x18
	private int macKeySize; //Field offset: 0x20

	public int MacKeySize
	{
		 get { } //Length: 4
	}

	public IesParameters(byte[] derivation, byte[] encoding, int macKeySize) { }

	public int get_MacKeySize() { }

	public byte[] GetDerivationV() { }

	public byte[] GetEncodingV() { }

}
