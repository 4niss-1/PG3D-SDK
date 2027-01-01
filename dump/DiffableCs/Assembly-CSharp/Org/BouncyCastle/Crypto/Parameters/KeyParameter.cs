namespace Org.BouncyCastle.Crypto.Parameters;

public class KeyParameter : ICipherParameters
{
	private readonly byte[] key; //Field offset: 0x10

	public KeyParameter(byte[] key) { }

	public KeyParameter(byte[] key, int keyOff, int keyLen) { }

	public byte[] GetKey() { }

}
