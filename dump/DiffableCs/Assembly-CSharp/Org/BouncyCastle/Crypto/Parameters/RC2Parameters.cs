namespace Org.BouncyCastle.Crypto.Parameters;

public class RC2Parameters : KeyParameter
{
	private readonly int bits; //Field offset: 0x18

	public int EffectiveKeyBits
	{
		 get { } //Length: 4
	}

	public RC2Parameters(byte[] key) { }

	public RC2Parameters(byte[] key, int keyOff, int keyLen) { }

	public RC2Parameters(byte[] key, int bits) { }

	public RC2Parameters(byte[] key, int keyOff, int keyLen, int bits) { }

	public int get_EffectiveKeyBits() { }

}
